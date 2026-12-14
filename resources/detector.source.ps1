#Requires -Version 5.1
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)] [hashtable] $CheckData,
    [string[]] $MinecraftProfile = @(),
    [string[]] $FileRoot = @(),
    [string] $SampleCsv,
    [string[]] $AdditionalSample = @(),
    [string] $ModPolicyCsv,
    [string] $SysmonEvtx,
    [string] $SysmonXml,
    [switch] $LiveSysmon,
    [switch] $ReportProgress,
    [switch] $LiveArtifacts,
    [string] $JournalTraceCsv,
    [string] $NetworkUsageCsv,
    [string] $PcaLaunchPath = (Join-Path $env:SystemRoot 'AppCompat\pca\PcaAppLaunchDic.txt'),
    [string] $JournalBeforeCsv,
    [string] $JournalAfterCsv,
    [string] $PrefetchPath = (Join-Path $env:SystemRoot 'Prefetch'),
    [DateTimeOffset] $Since = [DateTimeOffset]::UtcNow.AddDays(-7),
    [ValidateRange(1, 200000)] [int] $MaxFiles = 10000,
    [ValidateRange(1, 500000)] [int] $MaxEvents = 50000
)
$scanStartedAt = [DateTimeOffset]::UtcNow
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
if (@($LiveSysmon, $SysmonEvtx, $SysmonXml).Where({ $_ }).Count -gt 1) { throw 'Choose one Sysmon input.' }
if ([bool]$JournalBeforeCsv -ne [bool]$JournalAfterCsv) { throw 'Supply both journal snapshots.' }
$samples = @{}
$matchedArchives = @{}
$policy = @{}
$seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$minecraft = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$findings = [Collections.Generic.List[object]]::new()
$coverage = [Collections.Generic.List[object]]::new()
$loaderSizes = ($CheckData['ProgramLengths'])
$dllSizes = ($CheckData['LibraryLengths'])
$candidateSizes = $CheckData['CandidateLengths']
$exactSizes = $loaderSizes + $dllSizes + $candidateSizes
function Add-Coverage($Source, $State, $Detail) {
    $coverage.Add([pscustomobject]@{ Source = $Source; State = $State; Detail = $Detail })
}
function Add-Finding($Status, $Family, $Source, $Path, $Evidence, $Time = '', $Hash = '', $Record = '') {
    if ($Path -match '^\\\\\?\\[a-z]:\\') { $Path = $Path.Substring(4) }
    if ($Family -eq $CheckData['CandidateFamily']) {
        switch ($Status) {
            'KnownSample'             { $Status = 'CandidateFile' }
            'ExecutionObserved'       { $Status = 'CandidateProcess' }
            'ModuleLoadObserved'      { $Status = 'CandidateModule' }
            'KnownSampleRemoteThread' { $Status = 'CandidateActivity' }
        }
    }
    $key = "$Status|$Family|$Source|$Path|$Time|$Record"
    if (!$seen.Add($key)) { return }
    $findings.Add([pscustomobject]@{
        Status = $Status; Family = $Family; Source = $Source; Path = $Path
        Evidence = $Evidence; Time = [string]$Time; SHA256 = $Hash; Record = [string]$Record
    })
}
function Get-Value($Object, [string[]] $Names) {
    foreach ($name in $Names) {
        $property = $Object.PSObject.Properties[$name]
        if ($property -and [string]$property.Value) { return ([string]$property.Value).Trim() }
    }
    return ''
}
function Get-SampleKey([string] $FileHash) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        $bytes = [Text.Encoding]::ASCII.GetBytes($FileHash.ToUpperInvariant())
        return [BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-', '')
    } finally { $sha.Dispose() }
}
function Register-SampleKey([string] $LookupKey, [string] $Family, [string] $Variant) {
    if ($samples.ContainsKey($LookupKey)) {
        $existing = $samples[$LookupKey]
        if ($existing.Family -ne $Family -or $existing.Variant -ne $Variant) {
            throw 'Conflicting sample labels.'
        }
        return
    }
    $samples[$LookupKey] = [pscustomobject]@{ Family = $Family; Variant = $Variant }
}
function Register-Sample($Hash, $Family, $Variant) {
    if ($Hash -notmatch '^[a-f0-9]{64}$' -or !$Family -or !$Variant) {
        throw 'Sample rows require SHA256, Family and Variant.'
    }
    Register-SampleKey (Get-SampleKey $Hash) $Family $Variant
}
function Get-PeKind([IO.BinaryReader] $Reader) {
    $stream = $Reader.BaseStream
    if ($stream.Length -lt 88 -or $Reader.ReadUInt16() -ne 0x5a4d) { return '' }
    $stream.Position = 60
    $offset = $Reader.ReadUInt32()
    if ($offset -lt 64 -or $offset -gt $stream.Length - 26) { return '' }
    $stream.Position = $offset
    if ($Reader.ReadUInt32() -ne 0x4550) { return '' }
    $stream.Position = $offset + 20
    $optionalSize = $Reader.ReadUInt16()
    $characteristics = $Reader.ReadUInt16()
    if ($optionalSize -lt 2 -or $offset + 24 + $optionalSize -gt $stream.Length -or
        $Reader.ReadUInt16() -notin @(0x10b, 0x20b) -or !($characteristics -band 2)) { return '' }
    if ($characteristics -band 0x2000) { return 'DLL' }
    return 'EXE'
}
foreach ($reference in $CheckData['Samples']) {
    Register-SampleKey ($reference[0]) ($reference[1]) ($reference[2])
}
if ($SampleCsv) {
    Import-Csv -LiteralPath $SampleCsv | ForEach-Object {
        Register-Sample (Get-Value $_ 'SHA256') (Get-Value $_ 'Family') (Get-Value $_ 'Variant')
    }
}
foreach ($samplePath in $AdditionalSample) {
    $item = Get-Item -LiteralPath $samplePath
    $stream = [IO.File]::OpenRead($item.FullName)
    $reader = [IO.BinaryReader]::new($stream)
    try {
        if (!(Get-PeKind $reader)) { throw "Expected a PE sample: $samplePath" }
        $stream.Position = 0
        $sha = [Security.Cryptography.SHA256]::Create()
        try { $hash = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '') }
        finally { $sha.Dispose() }
    } finally { $reader.Dispose() }
    Register-Sample $hash ($CheckData['AdditionalLabel']) ($CheckData['AdditionalVariant'])
}
if ($ModPolicyCsv) {
    Import-Csv -LiteralPath $ModPolicyCsv | ForEach-Object {
        $id = Get-Value $_ 'ModId'
        $family = Get-Value $_ 'Family'
        if ($id -notmatch '^[a-z][a-z0-9_-]{1,63}$' -or !$family) { throw 'Mod policy rows require ModId and Family.' }
        if ($policy.ContainsKey($id) -and $policy[$id] -ne $family) { throw "Conflicting mod labels for $id." }
        $policy[$id] = $family
    }
}
$labelPattern = $CheckData['Display']
$exePattern = $CheckData['ShortExe']
$folderPattern = $CheckData['Parent']
$programPattern = $CheckData['Program']
$aliases = [ordered]@{}
foreach ($pair in $CheckData['Aliases']) { $aliases[$pair[0]] = $pair[1] }
function Find-NameHints([string] $Name, [string] $Source, [string] $Path, $Time = '', [string] $Context = '') {
    if ($Name -match $programPattern -and $Path -match '[\\/]') {
        $parent = ($Path -split '[\\/]')[-2]
        if ($parent -match $folderPattern) {
            Add-Finding 'Review' ($CheckData['ProductLabel']) $Source $Path "Name matched: $parent\$Name$Context" $Time
        }
    }
    foreach ($entry in $aliases.GetEnumerator()) {
        if ($Name -match ('(?<![a-z0-9])(?:' + $entry.Value + ')(?![a-z])')) {
            Add-Finding 'Review' $entry.Key $Source $Path "Name matched: $Name$Context" $Time
        }
    }
}
function Test-ModId([string] $Id, [string] $Path, [string] $Source, [string] $Status, $Time = '') {
    if ($policy.ContainsKey($Id)) {
        Add-Finding $Status $policy[$Id] $Source $Path "Server policy matched mod ID $Id." $Time
    } elseif ($Id -in ($CheckData['Mods'])) {
        Add-Finding 'Review' ($CheckData['ModLabel']) $Source $Path "Mod ID: $Id. Verify the server policy." $Time
    } else {
        Find-NameHints $Id $Source $Path $Time
    }
}
function Read-ZipText($Entry) {
    if (!$Entry -or $Entry.Length -gt 262144) { return '' }
    $binary = [IO.BinaryReader]::new($Entry.Open())
    try { $bytes = $binary.ReadBytes(262145) } finally { $binary.Dispose() }
    if ($bytes.Length -ne $Entry.Length -or $bytes.Length -gt 262144) { return '' }
    $reader = [IO.StreamReader]::new([IO.MemoryStream]::new($bytes, $false))
    try { return $reader.ReadToEnd() } finally { $reader.Dispose() }
}

# A package may have been renamed or repacked. Only read fixed, bounded entries.
function Test-PackageReference($Archive) {
    $member = $Archive.GetEntry($CheckData['PackageMember'])
    if (!$member -or !$member.Length) { return $false }
    foreach ($part in $CheckData['PackageParts']) {
        $entry = $Archive.GetEntry($part[0])
        $length = [int]$part[1]
        if (!$entry -or $entry.Length -ne $length -or $length -gt 65536) { return $false }
        $reader = [IO.BinaryReader]::new($entry.Open())
        try { $bytes = $reader.ReadBytes($length + 1) } finally { $reader.Dispose() }
        if ($bytes.Length -ne $length) { return $false }
        $digest = [Security.Cryptography.SHA256]::Create()
        try { $partHash = [BitConverter]::ToString($digest.ComputeHash($bytes)).Replace('-', '') }
        finally { $digest.Dispose() }
        if ((Get-SampleKey $partHash) -ne $part[2]) { return $false }
    }
    return $true
}

function Get-JarIds($Archive, [string] $Path) {
    $fabric = Read-ZipText ($Archive.GetEntry('fabric.mod.json'))
    if ($fabric) {
        $metadata = $fabric | ConvertFrom-Json
        $id = Get-Value $metadata 'id'
        $displayName = Get-Value $metadata 'name'
        if (($id -match $labelPattern -or $id -eq ($CheckData['ShortId'])) -and $displayName -match $labelPattern) {
            Add-Finding 'PolicyNamedClient' ($CheckData['ProductLabel']) 'JAR metadata' $Path 'Идентификатор и название клиента совпали.'
        } else {
            Find-NameHints $displayName 'JAR metadata' $Path
        }
        if ($id) { $id }
    }
    $quilt = Read-ZipText ($Archive.GetEntry('quilt.mod.json'))
    if ($quilt) {
        $metadata = $quilt | ConvertFrom-Json
        $loader = $metadata.PSObject.Properties['quilt_loader']
        if ($loader -and $loader.Value) {
            $id = Get-Value $loader.Value 'id'
            if ($id) { $id }
        }
    }
    foreach ($name in @('META-INF/mods.toml','META-INF/neoforge.mods.toml')) {
        $section = ''
        foreach ($line in ((Read-ZipText ($Archive.GetEntry($name))) -split '\r?\n')) {
            if ($line -match '^\s*\[') { $section = $line.Trim() -replace '\s*#.*$', '' }
            if ($section -eq '[[mods]]' -and $line -match '^\s*modId\s*=\s*["'']([a-z][a-z0-9_-]{1,63})["'']\s*(?:#.*)?$') {
                $Matches[1]
            }
            if ($section -eq '[[mods]]' -and $line -match '^\s*displayName\s*=\s*["'']([^"'']{1,100})["'']') {
                Find-NameHints $Matches[1] 'JAR metadata' $Path
            }
        }
    }
    foreach ($line in ((Read-ZipText ($Archive.GetEntry('META-INF/MANIFEST.MF'))) -split '\r?\n')) {
        if ($line -match '^(?:Implementation-Title|Specification-Title|Main-Class):\s*(.{1,180})$') {
            Find-NameHints $Matches[1] 'JAR metadata' $Path
        }
    }
}
function Test-LibraryMarkers([IO.BinaryReader] $Reader) {
    $stream = $Reader.BaseStream
    $stream.Position = 0
    $bytes = $Reader.ReadBytes([int][Math]::Min($stream.Length, 16MB))
    $ascii = [Text.Encoding]::ASCII.GetString($bytes)
    foreach ($marker in ($CheckData['AsciiMarkers'])) {
        if ($ascii.IndexOf($marker, [StringComparison]::Ordinal) -lt 0) { return $false }
    }
    $startup = ($CheckData['WideMarker'])
    foreach ($offset in 0,1) {
        $count = $bytes.Length - $offset
        $wide = [Text.Encoding]::Unicode.GetString($bytes, $offset, $count - ($count % 2))
        if ($wide.IndexOf($startup, [StringComparison]::Ordinal) -ge 0) { return $true }
    }
    return $false
}
function Get-SizeHint([IO.BinaryReader] $Reader, [string] $Kind) {
    $stream = $Reader.BaseStream
    $size = $stream.Length
    if ($Kind -eq 'DLL' -and $size -eq ($CheckData['PreviousLength'])) {
        return "Exact $Kind size from the previous Everything rules: $size bytes."
    }
    if ($Kind -ne 'DLL') { return '' }
    if ($size -in ($CheckData['ReferenceLengths'])) {
        return (($CheckData['LengthMessage']) -f $size)
    }
    if ($size -eq ($CheckData['SmallLength'])) {
        $stream.Position = 0
        $ascii = [Text.Encoding]::ASCII.GetString($Reader.ReadBytes([int]$size))
        if ($ascii.IndexOf(($CheckData['ClassPath']), [StringComparison]::OrdinalIgnoreCase) -ge 0) {
            return ($CheckData['SmallMessage'])
        }
    }
    return ''
}
# Passive checks only. Only keep paths, status and time; never store the source text.
$matchedScripts = @{}
$scriptDeadline = [TimeSpan]::FromMilliseconds(180)
$scriptOptions = [Text.RegularExpressions.RegexOptions]::CultureInvariant
$scriptSignals = @(
    foreach ($pattern in $CheckData['ScriptSignals']) { [regex]::new($pattern,$scriptOptions,$scriptDeadline) }
)
$scriptInvocation = [regex]::new($CheckData['ScriptInvocation'],$scriptOptions,$scriptDeadline)
# Ignore quoted examples, docstrings and comments. The prefilter prevents
# tokenisation of unrelated text documents. Line breaks bound ordinary strings.
$omitScriptText = [regex]::new(@'
(?m)#[^\r\n]*|'''[\s\S]*?'''|"""[\s\S]*?"""|'(?:\\[^\r\n]|[^'\\\r\n])*'|"(?:\\[^\r\n]|[^"\\\r\n])*"
'@,$scriptOptions,$scriptDeadline)

function Test-ScriptProfile([string] $Text) {
    if (!$Text -or $Text.Length -gt 262144 -or $Text.IndexOf([char]0) -ge 0) { return $false }
    if ($Text.IndexOf($CheckData['ScriptPrelude'],[StringComparison]::OrdinalIgnoreCase) -lt 0) { return $false }
    if (!$scriptSignals[1].IsMatch($Text)) { return $false }
    $clean = $omitScriptText.Replace($Text,' ')
    foreach ($signal in $scriptSignals) {
        if (!$signal.IsMatch($clean)) { return $false }
    }
    return $true
}

function Read-ScriptReference($Reader, [string] $Path, [string] $FullName) {
    $stream = $Reader.BaseStream
    if ($stream.Length -lt 80 -or $stream.Length -gt 262144) { return }
    $stream.Position = 0
    $decoder = [IO.StreamReader]::new($stream,[Text.Encoding]::UTF8,$true,4096,$true)
    try { $body = $decoder.ReadToEnd() } finally { $decoder.Dispose() }
    if (!(Test-ScriptProfile $body)) { return }
    $key = $FullName -replace '^\\\\\?\\(?=[a-z]:\\)',''
    $matchedScripts[$key] = $Path
    $detail = 'В тексте совпали несколько признаков из образца Python. Это может быть сохранённая инструкция. Запуск по содержимому файла установить нельзя.'
    Add-Finding 'CandidateScript' $CheckData['CandidateFamily'] 'Содержимое файла' $Path $detail
}

function Read-ScriptEvent($EventRecord) {
    $fields = $EventRecord.Fields
    $image = $fields['Image']
    if (!$image -or $image -notmatch $CheckData['ScriptRuntime'] -or !$fields['CommandLine']) { return }
    try {
        $command = $scriptInvocation.Match($fields['CommandLine'])
        if (!$command.Success) { return }
        if ($command.Groups['body'].Success) {
            $line = $command.Groups['body'].Value.Trim()
            if ($line.Length -ge 2 -and $line[0] -eq '"' -and $line[$line.Length-1] -eq '"') {
                $line = $line.Substring(1,$line.Length-2).Replace('\"','"')
            }
            if (Test-ScriptProfile $line) {
                Add-Finding 'CandidateScriptInline' $CheckData['CandidateFamily'] 'Sysmon 1' $image 'В команде запуска Python совпала группа признаков из образца. Результат выполнения неизвестен.' $EventRecord.Time '' $EventRecord.Record
            }
            return
        }
        if (!$matchedScripts.Count) { return }
        $arg = $command.Groups['file'].Value.Trim('"')
        if (!$arg) { return }
        # Do not open anything named in the command line. Compare paths in memory.
        if ($arg -match '^[a-z]:[\\/]') {
            $resolved = [IO.Path]::GetFullPath($arg)
        } elseif ($fields['CurrentDirectory'] -match '^[a-z]:[\\/]' -and ![IO.Path]::IsPathRooted($arg)) {
            $resolved = [IO.Path]::GetFullPath([IO.Path]::Combine($fields['CurrentDirectory'],$arg))
        } else { return }
        if ($matchedScripts.ContainsKey($resolved)) {
            Add-Finding 'CandidateScriptPath' $CheckData['CandidateFamily'] 'Sysmon 1' $matchedScripts[$resolved] 'Python запускался с путём к найденному файлу. Содержимое файла в момент запуска неизвестно.' $EventRecord.Time '' $EventRecord.Record
        }
    } catch [Text.RegularExpressions.RegexMatchTimeoutException] {
        Add-Coverage 'События Python' 'Partial' 'Превышено время анализа одной из команд.'
    } catch [ArgumentException] { } catch [IO.IOException] { } catch [NotSupportedException] { }
}

# Store only archives already inspected during this scan.
$javaTraceTargets = @{}

function Add-JavaTraceTarget([string]$Path) {
    $javaTraceTargets[$Path] = $true
}

function Find-JavaTrace([string]$JarPath,[string]$Source,[string]$Artifact,[string]$Time = '') {
    if (!$JarPath -or $JarPath.Length -gt 32767 -or $JarPath -notmatch '\.jar$') { return }
    $name = ($JarPath -split '[\\/]')[-1]
    $family = $CheckData['ClassPairLabel']
    $known = $javaTraceTargets.ContainsKey($JarPath)
    if (!$known -and $name -notmatch ('(?i)^(?:' + $aliases[$family] + ')(?:[ ._-]+[\w ._-]+)?\.jar$')) { return }
    $reason = if ($known) { 'Путь совпал с архивом, который чекер нашёл на диске.' } else { 'Имя архива совпало с одним из искомых имён.' }
    $detail = "Источник: $Artifact. $reason Запись не устанавливает, какое содержимое было в архиве в момент обращения."
    Add-Finding 'CandidateJavaTrace' $family $Source $JarPath $detail $Time
}

function Read-JavaLauncherLog([string]$LogPath) {
    try {
        $file = Get-Item -LiteralPath $LogPath -ErrorAction Stop
        if (($file.Attributes -band 0x441400) -or $file.Length -gt 4194304) {
            Add-Coverage 'JavaLauncher.log' 'Partial' 'Файл превышает лимит или недоступен локально.'
            return
        }
        $count = 0
        foreach ($line in (Get-Content -LiteralPath $LogPath -ErrorAction Stop | Select-Object -First 5001)) {
            if (++$count -gt 5000) { break }
            if ($line.Length -gt 32768 -or $line -notmatch $CheckData['ArchiveArgument']) { continue }
            $jar = if ($Matches[1]) { $Matches[1] } else { $Matches[2] }
            if ($jar -match '^[a-z]:[\\/]' -and $jar -notmatch '[\x00-\x1f]') {
                Find-JavaTrace $jar 'JavaLauncher.log' $LogPath
            }
        }
        $state = if ($count -gt 5000) {'Partial'} else {'Read'}
        Add-Coverage 'JavaLauncher.log' $state "Строк проверено: $([Math]::Min($count,5000)). Время запуска из лога не извлекается."
    } catch { Add-Coverage 'JavaLauncher.log' 'Unavailable' $_.Exception.GetBaseException().Message }
}

function Read-JavaPrefetchTraces($Files) {
    $selected = @($Files | Where-Object Name -match '^JAVA(?:W)?\.EXE-[0-9A-F]{8}\.pf$' | Sort-Object LastWriteTimeUtc -Descending)
    if (!$selected.Count) { Add-Coverage 'Java Prefetch' 'Unavailable' 'Записи запуска Java не найдены.'; return }
    $ok = 0
    foreach ($file in ($selected | Select-Object -First 80)) {
        try {
            if ($file.Attributes -band 0x441400) { continue }
            $parsed = [LocalJournal]::ReadJavaPrefetch($file.FullName)
            $ok++
            if (!$parsed.LastRunUtc -or $parsed.LastRunUtc -lt $Since.UtcDateTime -or $parsed.LastRunUtc -gt $scanStartedAt.UtcDateTime) { continue }
            foreach ($jar in $parsed.JarPaths) {
                # Prefetch device paths cannot be assumed to share the same drive letter.
                if ($jar -match '^(?:[a-z]:[\\/]|\\DEVICE\\HARDDISKVOLUME\d+\\|\\VOLUME\{[a-f0-9-]+\}\\)') {
                    Find-JavaTrace $jar 'Java Prefetch' $file.FullName $parsed.LastRunUtc.ToString('o')
                }
            }
        } catch { continue }
    }
    $state = if ($ok -eq 0) {'Unavailable'} elseif ($ok -lt $selected.Count) {'Partial'} else {'Read'}
    Add-Coverage 'Java Prefetch' $state "Разобрано $ok из $($selected.Count). В отчёте время последнего запуска Java, а не время обращения к JAR."
}


function Get-ClientIdentity([string]$Label) {
    if (!$Label) { return '' }
    $label = $Label.Trim()
    if ($label -match $labelPattern) { return $CheckData['ProductLabel'] }
    if ($label -notmatch '\.(?:exe|jar)(?:\.disabled)?$') { $label += '.exe' }
    if ($label -match $CheckData['ClientName']) {
        return ($Matches['product'] -replace '[ ._-]','').ToLowerInvariant()
    }
    return ''
}

function Test-JavaClassHeader($Entry) {
    if (!$Entry -or $Entry.Length -lt 24) { return $false }
    $reader = [IO.BinaryReader]::new($Entry.Open())
    try { $header=$reader.ReadBytes(10) } finally { $reader.Dispose() }
    return $header.Length -eq 10 -and $header[0] -eq 202 -and $header[1] -eq 254 -and
        $header[2] -eq 186 -and $header[3] -eq 190 -and $header[6] -eq 0 -and
        $header[7] -ge 45 -and ($header[8] -gt 0 -or $header[9] -gt 1)
}

function Find-VerifiedJar($Archive, $Path, $Hash, [string[]]$Ids) {
    $mod = $CheckData['ModContentRule']
    if ((Test-JavaClassHeader ($Archive.GetEntry($mod[1]))) -and
        (($mod[0] -in $Ids) -or (Test-JavaClassHeader ($Archive.GetEntry($mod[2]))))) {
        Add-Finding 'VerifiedClientContent' $mod[0] 'JAR structure' $Path 'Найдены характерные классы мода и его ID либо второй характерный класс.' '' $Hash
        return
    }

    $metadataText = Read-ZipText ($Archive.GetEntry('fabric.mod.json'))
    if (!$metadataText) { return }
    $metadata = $metadataText | ConvertFrom-Json
    $identity = Get-ClientIdentity (Get-Value $metadata 'name')
    $id = Get-Value $metadata 'id'
    if (!$identity -or !$id) { return }
    $idMatches = if ($identity -eq $CheckData['ProductLabel']) {
        $id -eq $CheckData['ShortId'] -or ($id -replace '_',' ') -match $labelPattern
    } else { (Get-ClientIdentity ($id -replace '_',' ')) -eq $identity }
    if (!$idMatches) { return }

    # Validate that the declared client entry point is actually packaged.
    $property = $metadata.PSObject.Properties['entrypoints']
    if (!$property -or !$property.Value) { return }
    $entrypoints = $property.Value
    foreach ($group in @('client','main')) {
        $values = $entrypoints.PSObject.Properties[$group]
        if (!$values -or !$values.Value) { continue }
        foreach ($value in (@($values.Value) | Select-Object -First 24)) {
            $entry = if ($value -is [string]) { $value } else { Get-Value $value 'value' }
            if ($entry -notmatch '^[\w$]+(?:\.[\w$]+){1,30}(?:::[\w$]+)?$') { continue }
            $classPath = (($entry -split '::')[0] -replace '\.','/') + '.class'
            if (!(Test-JavaClassHeader ($Archive.GetEntry($classPath)))) { continue }
            $family = if ($identity -eq $CheckData['ProductLabel']) { $identity } else { $CheckData['ClientLabel'] }
            Add-Finding 'VerifiedClientContent' $family 'JAR structure' $Path "ID $id, название в метаданных и объявленный класс запуска совпали." '' $Hash
            return
        }
    }
}

function Find-VerifiedExe($File,$Path,$Hash,$Info,$ExactSize) {
    $name = Get-ClientIdentity $File.Name
    $product = Get-ClientIdentity $Info.ProductName
    if (!$product) { $product = Get-ClientIdentity $Info.FileDescription }
    $original = Get-ClientIdentity $Info.OriginalFilename
    if (!$original) { $original = Get-ClientIdentity $Info.InternalName }
    if (!$product) { return }
    $evidence = $null
    if ($original -eq $product -and $name -eq $product) {
        $evidence = 'Совпали имя EXE, название продукта и внутреннее имя в файле.'
    }
    if ($ExactSize -and ($name -eq $product -or $original -eq $product)) {
        $signature = Get-AuthenticodeSignature -LiteralPath $Path -ErrorAction SilentlyContinue
        if ($signature -and $signature.Status -eq 'Valid' -and $signature.SignerCertificate) {
            $publisher = $signature.SignerCertificate.GetNameInfo([Security.Cryptography.X509Certificates.X509NameType]::SimpleName,$false)
            if ($publisher -in $CheckData['LoaderPublishers']) {
                $evidence = 'Совпали точный размер из Everything, проверенная подпись издателя и сведения о продукте.'
            }
        }
        if (!$evidence -and $original -eq $product) {
            $evidence = 'Совпали точный размер из Everything, название продукта и внутреннее имя EXE.'
        }
    }
    if ($evidence) {
        $family = if ($product -eq $CheckData['ProductLabel']) { $product } else { $CheckData['ClientLabel'] }
        Add-Finding 'VerifiedClientContent' $family 'Windows metadata' $Path $evidence '' $Hash
    }
}

function Inspect-File($File) {
    $path = $File.FullName
    $inWindows = ($path -replace '^\\\\\?\\(?=[a-z]:\\)','').StartsWith($env:SystemRoot.TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase)
    if ($path.Length -ge 260 -and $path -match '^[a-z]:\\') { $path = '\\?\' + $path }
    $namedCandidate = $File.Name -match '\.(jar|exe|dll|zip|rar|7z)(?:\.disabled)?$'
    if ($File.Extension -eq '.lnk') { Find-NameHints $File.Name 'Shortcut name' $path }
    $reader = [IO.BinaryReader]::new([IO.File]::OpenRead($path))
    try {
        $kind = Get-PeKind $reader
        $reader.BaseStream.Position = 0
        $zip = !$kind -and $reader.BaseStream.Length -ge 4 -and $reader.ReadUInt32() -eq 0x04034b50
        $loaderSize = $reader.BaseStream.Length -in $loaderSizes
        if (!$namedCandidate -and !$kind -and !$zip) {
            if ($File.Name -match '\.(?:pyw?|txt)(?:\.disabled)?$') {
                Read-ScriptReference $reader $path $File.FullName
            }
            return
        }
        if ($zip -and !$namedCandidate -and $File.Length -gt 64MB) { return }
        $reader.BaseStream.Position = 0
        $sha = [Security.Cryptography.SHA256]::Create()
        try { $hash = [BitConverter]::ToString($sha.ComputeHash($reader.BaseStream)).Replace('-', '') }
        finally { $sha.Dispose() }
        $lookupKey = Get-SampleKey $hash
        $libraryMarkers = $kind -eq 'DLL' -and !$samples.ContainsKey($lookupKey) -and (Test-LibraryMarkers $reader)
        $classPair = $false
        if ($kind -eq 'DLL' -and !$samples.ContainsKey($lookupKey) -and !$libraryMarkers) {
            $reader.BaseStream.Position = 0
            $bytes = $reader.ReadBytes([int][Math]::Min($reader.BaseStream.Length,16MB))
            $encodings = @(
                [Text.Encoding]::ASCII.GetString($bytes),
                [Text.Encoding]::Unicode.GetString($bytes,0,$bytes.Length-($bytes.Length%2)),
                [Text.Encoding]::Unicode.GetString($bytes,1,$bytes.Length-1-(($bytes.Length-1)%2))
            )
            foreach ($value in $encodings) {
                if ($value.IndexOf(($CheckData['EntryOne']),[StringComparison]::OrdinalIgnoreCase) -ge 0 -and
                    $value.IndexOf(($CheckData['EntryTwo']),[StringComparison]::OrdinalIgnoreCase) -ge 0) {
                    $classPair = $true
                    break
                }
            }
        }
        $sizeHint = if ($kind -and !$samples.ContainsKey($lookupKey) -and !$libraryMarkers -and !$classPair) { Get-SizeHint $reader $kind }
    } finally { $reader.Dispose() }
    $windowsFile = $inWindows -and $kind -and $File.Extension -in @('.exe','.dll','.sys')
    if (!$samples.ContainsKey($lookupKey) -and $windowsFile) {
        $signature = Get-AuthenticodeSignature -LiteralPath $path -ErrorAction SilentlyContinue
        if ($signature -and $signature.Status -eq 'Valid' -and $signature.SignerCertificate.Subject -match '(?:^|,\s*)O=Microsoft Corporation(?:,|$)') { return }
    }
    if ($namedCandidate -or $kind -or $zip) { Find-NameHints $File.Name 'File name' $path }
    if ($samples.ContainsKey($lookupKey)) {
        $sample = $samples[$lookupKey]
        if ($zip -and $sample.Family -eq $CheckData['CandidateFamily']) {
            $matchedArchives[$File.FullName] = $true
        }
        if ($zip -and $sample.Family -eq $CheckData['ClassPairLabel']) { Add-JavaTraceTarget $File.FullName }
        Add-Finding 'KnownSample' $sample.Family 'File' $path $sample.Variant '' $hash
    } elseif ($libraryMarkers) {
        Add-Finding 'Review' ($CheckData['MarkerLabel']) 'DLL strings' $path ($CheckData['MarkerMessage']) '' $hash
    } elseif ($classPair) {
        Add-Finding 'Review' ($CheckData['ClassPairLabel']) 'DLL strings' $path 'Two known class markers in the same DLL.' '' $hash
    } elseif ($sizeHint -and !$inWindows) {
        Add-Finding 'Review' 'Size candidate' 'Everything size rules' $path $sizeHint '' $hash
    } elseif ($kind -and !$namedCandidate) {
        Add-Finding 'Review' 'Disguised Windows executable' 'PE header' $path "Valid $kind header under extension '$($File.Extension)'." '' $hash
    }
    if (!$windowsFile -and ($kind -eq 'EXE' -or ($zip -and $File.Name -match '\.jar(?:\.disabled)?$')) -and !$samples.ContainsKey($lookupKey) -and
        $File.Name -match ($CheckData['ClientName'])) {
        Add-Finding 'PolicyNamedClient' ($CheckData['ClientLabel']) 'Файл известного клиента' $path 'Имя клиента и формат EXE или JAR совпали.'
    }
    if ($kind -and !$windowsFile -and !$samples.ContainsKey($lookupKey)) {
        $versionInfo = [Diagnostics.FileVersionInfo]::GetVersionInfo($path)
        if ($kind -eq 'EXE') {
            Find-VerifiedExe $File $path $hash $versionInfo $loaderSize
            $nameConsistent = $versionInfo.OriginalFilename -match $labelPattern -or $versionInfo.InternalName -match $labelPattern
            $displayConsistent = $versionInfo.ProductName -match $labelPattern -or $versionInfo.FileDescription -match $labelPattern
            if ($nameConsistent -and $displayConsistent) {
                Add-Finding 'PolicyNamedClient' ($CheckData['ProductLabel']) 'Windows metadata' $path 'Совпали сведения о продукте и внутреннее или исходное имя.'
            } elseif ($File.Name -match $labelPattern -and $File.Name -match '\.exe(?:\.disabled)?$' -and
                      $versionInfo.CompanyName -ne 'Microsoft Corporation') {
                Add-Finding 'PolicyNamedClient' ($CheckData['ProductLabel']) 'Файл известного клиента' $path 'Совпали полное имя загрузчика и формат EXE.'
            } elseif ($loaderSize -and $versionInfo.CompanyName -ne 'Microsoft Corporation' -and
                      ($nameConsistent -or $displayConsistent -or $File.Name -match $exePattern)) {
                Add-Finding 'PolicyNamedClient' ($CheckData['ProductLabel']) 'Имя и размер EXE' $path "Совпали имя, формат EXE и размер $($File.Length) байт."
            }
        }
        foreach ($label in @($versionInfo.ProductName,$versionInfo.OriginalFilename,$versionInfo.FileDescription,$versionInfo.InternalName)) {
            if ($label) { Find-NameHints $label 'Windows metadata' $path }
        }
    }
    if (!$zip -and $File.Name -notmatch '\.jar(?:\.disabled)?$') { return }
    if ($File.Length -gt 536870912) {
        Add-Coverage 'JAR structure' 'Partial' "Archive exceeded inspection limit: $path"
        return
    }
    $archive = [IO.Compression.ZipFile]::OpenRead($path)
    try {
        if ($File.Name -match '\.jar(?:\.disabled)?$' -and $File.Name -match $labelPattern -and !$samples.ContainsKey($lookupKey)) {
            foreach ($member in $archive.Entries) {
                if ($member.FullName -like '*.class') {
                    Add-Finding 'PolicyNamedClient' ($CheckData['ProductLabel']) 'Файл известного клиента' $path 'Совпали полное имя клиента и формат JAR.'
                    break
                }
            }
        }
        if ($File.Extension -eq '.zip') {
            foreach ($member in $archive.Entries) {
                if ($member.FullName -notmatch '\.(?:exe|jar)$') { continue }
                $entryName = ($member.FullName -split '[\\/]')[-1]
                if ($entryName -match $labelPattern) {
                    Add-Finding 'Review' ($CheckData['ProductLabel']) 'ZIP entry' $path $member.FullName
                } elseif ($member.Length -in $loaderSizes) {
                    Add-Finding 'Review' 'Size candidate' 'ZIP entry' $path "$($member.FullName) · $($member.Length) байт"
                }
            }
        }
        if (!$samples.ContainsKey($lookupKey) -and (Test-PackageReference $archive)) {
            $matchedArchives[$File.FullName] = $true
            Add-Finding 'CandidatePackage' $CheckData['CandidateFamily'] 'JAR structure' $path 'Внутренние компоненты совпали с образцами. Сам архив отличается.' '' $hash
        }
        $classS = $archive.GetEntry(($CheckData['EntryOne']))
        $classF = $archive.GetEntry(($CheckData['EntryTwo']))
        if ($File.Length -ge ($CheckData['MinJar']) -and $File.Length -le ($CheckData['MaxJar']) -and $classS -and $classF) {
            Add-JavaTraceTarget $File.FullName
            Add-Finding 'Review' ($CheckData['ClassPairLabel']) 'JAR structure' $path 'Both template class paths occur in this JAR.'
        }
        $ids = @(Get-JarIds $archive $path)
        if (!$samples.ContainsKey($lookupKey)) { Find-VerifiedJar $archive $path $hash $ids }
        foreach ($id in $ids) {
            Test-ModId $id $path 'JAR metadata' 'PolicyModPresent'
        }
    } finally { $archive.Dispose() }
}
$pending = [Collections.Generic.Queue[object]]::new()
if ($LiveArtifacts -and $MinecraftProfile.Count -and $env:APPDATA) {
    $legacy = Join-Path $env:APPDATA '.tlauncher\legacy\Minecraft\game'
    if ($legacy -notin $MinecraftProfile -and (Test-Path -LiteralPath (Join-Path $legacy 'versions') -PathType Container)) {
        $MinecraftProfile += $legacy
    }
}
if ($ReportProgress) { Write-Progress -Activity 'Проверка' -Status 'Чтение профиля и журналов Minecraft' -PercentComplete 10 }
$directories = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($profile in $MinecraftProfile) {
    try {
        $profile = (Get-Item -LiteralPath $profile).FullName
        foreach ($area in @('mods','versions')) {
            $folder = Join-Path $profile $area
            if (Test-Path -LiteralPath $folder -PathType Container) { $pending.Enqueue($folder) }
        }
        $logs = Join-Path $profile 'logs'
        if (!(Test-Path -LiteralPath $logs -PathType Container)) {
            Add-Coverage 'Minecraft logs' 'Unavailable' $logs
            continue
        }
        $logFiles = @(Get-ChildItem -LiteralPath $logs -File | Where-Object {
            $_.Name -match '^(latest\.log|\d{4}-\d{2}-\d{2}-\d+\.log\.gz)$' -and
            $_.LastWriteTimeUtc -ge $Since.UtcDateTime
        } | Sort-Object LastWriteTimeUtc -Descending)
        if ($logFiles.Count -gt 30) { Add-Coverage 'Minecraft logs' 'Partial' 'Limited to 30 newest logs per profile.' }
        foreach ($file in ($logFiles | Select-Object -First 30)) {
            $stream = $null
            try {
                $stream = [IO.File]::Open($file.FullName, 'Open', 'Read', 'ReadWrite')
                if ($file.Extension -eq '.gz') { $stream = [IO.Compression.GZipStream]::new($stream, 'Decompress') }
                $reader = [IO.StreamReader]::new($stream)
                $count = 0
                $inModList = $false
                $line = $reader.ReadLine()
                while ($null -ne $line -and $count -lt 200000) {
                    $count++
                    if ($line -match '^\[[^\]]+\] \[[^\]]+\]: Loading \d+ mods:\s*$') {
                        $inModList = $true
                    } elseif ($inModList -and $line -match '^\s*[-|\\+]+\s+([a-z][a-z0-9_-]{1,63})\s+\S+') {
                        Test-ModId $Matches[1] $file.FullName 'Minecraft loader log' 'PolicyModListed' ''
                    } else { $inModList = $false }
                    $line = $reader.ReadLine()
                }
                if ($null -ne $line) { Add-Coverage 'Minecraft logs' 'Partial' "Line limit reached: $($file.FullName)" }
            } catch { Add-Coverage 'Minecraft logs' 'Partial' "$($file.FullName): $($_.Exception.Message)" }
            finally { if ($stream) { $stream.Dispose() } }
        }
        Add-Coverage 'Minecraft logs' 'Read' "$($logFiles.Count) recent log files found in $logs."
    } catch { Add-Coverage 'Minecraft profile' 'Unavailable' "$profile : $($_.Exception.Message)" }
}
foreach ($root in $FileRoot) { $pending.Enqueue($root) }
if ($LiveArtifacts) {
    # Look only for named loader installations at these locations, not their entire contents.
    $installParents = @($env:LOCALAPPDATA, $env:APPDATA, $env:ProgramFiles, ${env:ProgramFiles(x86)},
        $env:ProgramData, "$env:LOCALAPPDATA\Programs", "$env:SystemDrive\", $env:TEMP) + $MinecraftProfile
    foreach ($base in $installParents) {
        if (!$base -or ![IO.Directory]::Exists($base)) { continue }
        try {
            foreach ($child in ([IO.DirectoryInfo]::new($base)).EnumerateFileSystemInfos()) {
                if (($child -is [IO.DirectoryInfo] -and $child.Name -match $folderPattern) -or
                    ($child -is [IO.FileInfo] -and $child.Name -match $labelPattern)) {
                    $pending.Enqueue($child)
                }
            }
        } catch { Add-Coverage 'Files' 'Partial' "$base : $($_.Exception.Message)" }
    }
    # A large number of common DLLs must not fill the 2,000-result loader query.
    foreach ($sizes in @($loaderSizes,$dllSizes,$candidateSizes)) {
        try {
            $query = 'file: <' + (($sizes | ForEach-Object { 'size:'+$_ }) -join '|') + '>'
            $hits = @([EverythingIndex]::Search($query))
            foreach ($path in ($hits | Select-Object -First 2000)) {
                if ($path -match '^[a-zA-Z]:\\') { $pending.Enqueue($path) }
            }
            $state = if ($hits.Count -gt 2000) { 'Partial' } else { 'Read' }
            Add-Coverage 'Everything' $state "Кандидатов по размеру: $([Math]::Min($hits.Count,2000))."
        } catch {
            Add-Coverage 'Everything' 'Partial' ($_.Exception.GetBaseException().Message + ' Точные размеры проверяются в выбранных папках.')
            break
        }
    }
    try {
        $hits = @([EverythingIndex]::Search(($CheckData['IndexQuery'])))
        foreach ($path in ($hits | Select-Object -First 2000)) {
            if ($path -match '^[a-zA-Z]:\\') { $pending.Enqueue($path) }
        }
        $state = if ($hits.Count -gt 2000) { 'Partial' } else { 'Read' }
        Add-Coverage 'Everything · имена' $state "Кандидатов по имени: $([Math]::Min($hits.Count,2000))."
    } catch { Add-Coverage 'Everything · имена' 'Unavailable' $_.Exception.GetBaseException().Message }
}
if (!$MinecraftProfile.Count) { Add-Coverage 'Minecraft logs' 'NotRequested' 'No profile supplied.' }
# Enumerate names and lengths before spending the content budget. A deep Downloads
# subfolder can contain an exact match even after thousands of unrelated files.
if ($ReportProgress) { Write-Progress -Activity 'Проверка' -Status 'Поиск по именам и точным размерам' -PercentComplete 19 }
$priorityFiles = [Collections.Generic.List[IO.FileInfo]]::new()
$programFiles = [Collections.Generic.List[IO.FileInfo]]::new()
$otherFiles = [Collections.Generic.List[IO.FileInfo]]::new()
$visitedFiles = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$maxEntries = [Math]::Max(50000,$MaxFiles*6)
$queued = $pending.Count
$entryLimit = $false
$offline = 0
$hasCloudTags = $null -ne ('LocalJournal' -as [type])
while ($pending.Count) {
    $item = $pending.Dequeue()
    try {
        if ($item -is [string]) { $item = Get-Item -LiteralPath $item -Force }
        $attributes = [int]$item.Attributes
        if ($attributes -band [IO.FileAttributes]::ReparsePoint) {
            if (!$hasCloudTags) { $offline++; continue }
            if (![LocalJournal]::IsCloudItem($item.FullName)) { continue }
        }
        # A size match is evidence for review even if the body is locked or cloud-only.
        if ($item -is [IO.FileInfo] -and $item.Length -in $loaderSizes -and
            !($item.FullName -replace '^\\\\\?\\(?=[a-z]:\\)','').StartsWith($env:SystemRoot.TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase)) {
            Add-Finding 'Review' 'Size candidate' 'Everything size rules' $item.FullName "Точный размер · $($item.Length) байт"
        }
        # Offline, recall-on-open and recall-on-data-access must not trigger a cloud download.
        if ($attributes -band 0x441000) {
            $offline++
            Find-NameHints $item.Name 'Cloud name' $item.FullName
            continue
        }
        if ($item -is [IO.DirectoryInfo]) {
            if (!$directories.Add($item.FullName)) { continue }
            Find-NameHints $item.Name 'Folder name' $item.FullName
            if ($entryLimit) { continue }
            if ($item.FullName.Length -ge 235 -and $item.FullName -match '^[a-z]:\\') {
                $item = [IO.DirectoryInfo]::new('\\?\' + $item.FullName)
            }
            foreach ($child in $item.EnumerateFileSystemInfos()) {
                if ($queued -ge $maxEntries) { $entryLimit = $true; break }
                $pending.Enqueue($child)
                $queued++
            }
        } else {
            if (!$visitedFiles.Add($item.FullName)) { continue }
            if ($item.Length -in $exactSizes -or $item.Name -match $aliases[$CheckData['ProductLabel']] -or
                ($item.Name -match $programPattern -and $item.Directory.Name -match $folderPattern)) {
                $priorityFiles.Add($item)
            } elseif ($item.Name -match '\.(?:exe|jar|dll|zip|rar|7z|pyw?)(?:\.disabled)?$') {
                if ($programFiles.Count -lt $MaxFiles) { $programFiles.Add($item) }
            } elseif ($otherFiles.Count -lt $MaxFiles) {
                $otherFiles.Add($item)
            }
        }
    } catch { Add-Coverage 'Files' 'Partial' "$item : $($_.Exception.Message)" }
}
$fileCount = 0
foreach ($group in @($priorityFiles,$programFiles,$otherFiles)) {
    foreach ($item in $group) {
        if ($fileCount -ge $MaxFiles) { break }
        $fileCount++
        if ($ReportProgress -and ($fileCount -eq 1 -or $fileCount % 64 -eq 0)) {
            Write-Progress -Activity 'Проверка' -Status "Поиск по файлам · обработано $($fileCount - 1)" -PercentComplete 28
        }
        try { Inspect-File $item }
        catch {
            Find-NameHints $item.Name 'File name' $item.FullName
            Add-Coverage 'Files' 'Partial' "$($item.FullName) : $($_.Exception.Message)"
        }
    }
}
if ($offline) { Add-Coverage 'Cloud' 'Partial' "Локальное содержимое недоступно: $offline." }
if ($entryLimit -or $visitedFiles.Count -gt $fileCount) { Add-Coverage 'Files' 'Partial' "File limit reached. Inspected $fileCount of $($visitedFiles.Count) discovered files." }
elseif (!$MinecraftProfile.Count -and !$FileRoot.Count -and !$LiveArtifacts) { Add-Coverage 'Files' 'NotRequested' 'No paths supplied.' }
else { Add-Coverage 'Files' 'Read' "$fileCount files inspected." }
function Get-DeletionArea([string] $Path) {
    if ($Path -notmatch '^(?:[a-z]:\\|\\\\\?\\(?:[a-z]:|Volume\{[a-f0-9-]+\})\\|\\Device\\HarddiskVolume\d+\\)') { return '' }
    $windowsPrefetch = $PrefetchPath.TrimEnd('\') + '\'
    if ($Path.EndsWith('.pf', [StringComparison]::OrdinalIgnoreCase) -and (
        $Path.StartsWith($windowsPrefetch, [StringComparison]::OrdinalIgnoreCase) -or
        $Path -match '^(?:\\\\\?\\(?:[a-z]:|Volume\{[a-f0-9-]+\})|[a-z]:|\\Device\\HarddiskVolume\d+)\\Windows\\Prefetch\\[^\\]+\.pf$'
    )) { return 'Prefetch' }
    if ($Path -match '\\\$Recycle\.Bin\\S-1-[\d-]+\\\$[IR][^\\]+(?:\\.*)?$') { return 'Recycle Bin' }
    return ''
}
function Get-PrefetchChange([uint32] $Reason) {
    if ($Reason -band 0x200) { return 'DeletionObserved' }
    if ($Reason -band 0x3000) { return 'PrefetchRenamed' }
    if ($Reason -band 0x8000) { return 'PrefetchReparseChanged' }
    if ($Reason -band 0x800) { return 'PrefetchAttributesChanged' }
    return ''
}
function Read-SysmonFields($Event) {
    $fields = @{}
    foreach ($data in $Event.SelectNodes("*[local-name()='EventData']/*[local-name()='Data']")) {
        $fields[$data.GetAttribute('Name')] = $data.InnerText
    }
    return $fields
}
# Query only the reference host. Do not retain network history or connection data.
$scriptLookups = @{}
function Read-ScriptLookup($Fields,[DateTimeOffset]$When,[string]$Number) {
    if ($When -lt $Since -or $When -gt $scanStartedAt -or !$Fields['QueryName'] -or !$Fields['Image']) { return }
    if ($Fields['Image'] -notmatch $CheckData['ScriptRuntime'] -or
        $Fields['QueryName'].TrimEnd('.') -ine $CheckData['ScriptHost']) { return }
    $key = if ($Fields['ProcessGuid']) { $Fields['ProcessGuid'] } else { $Fields['Image'] }
    if (!$scriptLookups.ContainsKey($key) -or $When -gt $scriptLookups[$key].Time) {
        $scriptLookups[$key] = @{Time=$When;Image=$Fields['Image'];Record=$Number}
    }
}
function Read-ReferenceLookups($LogArguments,[string]$StartAt) {
    $domain = $CheckData['ScriptHost']
    if ($domain -notmatch '^[a-z0-9][a-z0-9.-]{1,250}[a-z0-9]$') { throw 'Invalid DNS reference' }
    $filter = "*[System[Provider[@Name='Microsoft-Windows-Sysmon'] and EventID=22 and TimeCreated[@SystemTime >= '$StartAt']] and EventData[Data[@Name='QueryName']='$domain' or Data[@Name='QueryName']='$domain.']]"
    $options = $LogArguments.Clone()
    $options.FilterXPath = $filter
    $limit = [Math]::Min(256,$MaxEvents)
    $options.MaxEvents = $limit + 1
    $count = 0
    try {
        Get-WinEvent @options | ForEach-Object {
            try {
                $count++
                if ($count -le $limit) {
                    $entry = [xml]$_.ToXml()
                    Read-ScriptLookup (Read-SysmonFields $entry.DocumentElement) ($_.TimeCreated.ToUniversalTime()) $_.RecordId
                }
            } finally { $_.Dispose() }
        }
        if ($count -gt $limit) { Add-Coverage 'Sysmon 22' 'Partial' 'Достигнут лимит целевых событий DNS.' }
    } catch {
        if ($_.FullyQualifiedErrorId -notlike 'NoMatchingEventsFound*') {
            Add-Coverage 'Sysmon 22' 'Partial' 'Проверка события DNS из образца недоступна.'
        }
    }
}

function Get-HostContext($Image, $Creation) {
    if (!$Image -and $Creation) { $Image = $Creation['Image'] }
    $description = [string]$Image
    if ($Image -match ($CheckData['RuntimePattern'])) {
        $runner = if ($Creation -and $Creation['CommandLine'] -match ($CheckData['InteractivePattern'])) { ($CheckData['InteractiveName']) } else { ($CheckData['RuntimeName']) }
        $description += " ($runner)"
    } elseif ($Image -match ($CheckData['OtherRuntimePattern'])) { $description += ($CheckData['OtherRuntimeName']) }
    if ($Creation -and $Creation['IntegrityLevel']) { $description += "; integrity: $($Creation['IntegrityLevel'])" }
    return $description
}
function Read-MinecraftSequence($Records, $MinecraftGuids) {
    $sessions = @{}
    foreach ($record in ($Records | Where-Object Id -in @(1,5) | Sort-Object Time)) {
        $fields = $record.Fields
        $guid = $fields['ProcessGuid']
        if ($record.Id -eq 5) {
            foreach ($key in @($sessions.Keys)) {
                if ($sessions[$key].Guid -eq $guid) { $sessions.Remove($key) }
            }
            continue
        }
        $user = $fields['User']
        if (!$user -or !$guid) { continue }
        $key = "$user|$($fields['TerminalSessionId'])"
        $currentTime = [DateTimeOffset]$record.Time
        $session = $sessions[$key]
        if ($session -and ($currentTime - $session.Start).TotalHours -gt ($CheckData['WindowHours'])) {
            $sessions.Remove($key)
            $session = $null
        }
        if ($MinecraftGuids.Contains($guid)) {
            if (!$session) { $sessions[$key] = @{Guid=$guid;Start=$currentTime;Elevated=$null} }
            continue
        }
        if (!$session -or $currentTime -le $session.Start) { continue }
        $image = $fields['Image']
        if ($image -match ($CheckData['ElevatedPattern']) -and $fields['IntegrityLevel'] -eq 'High') {
            $session.Elevated = $record
            Add-Finding 'ElevatedAfterMinecraft' 'Хронология' 'Хронология Sysmon' $image "Minecraft запущен $($session.Start.ToString('o'))." $record.Time '' $record.Record
        } elseif ($image -match ($CheckData['RuntimePattern'])) {
            $previous = $session.Elevated
            $status = if ($previous -and [string]::CompareOrdinal($previous.Time,$record.Time) -lt 0) { 'PythonAfterElevated' } else { 'PythonAfterMinecraft' }
            $detail = "Minecraft запущен $($session.Start.ToString('o'))."
            if ($status -eq 'PythonAfterElevated') { $detail += " До Python запущен $($previous.Fields['Image']) с повышенными правами, $($previous.Time)." }
            Add-Finding $status 'Хронология' 'Хронология Sysmon' $image $detail $record.Time '' $record.Record
        }
    }
}
$records = [Collections.Generic.List[object]]::new()
if ($SysmonEvtx -or $SysmonXml -or $LiveSysmon) {
    if ($ReportProgress) { Write-Progress -Activity 'Проверка' -Status 'Анализ событий Sysmon' -PercentComplete 65 }
    try {
        $start = $Since.UtcDateTime.ToString('yyyy-MM-ddTHH:mm:ss.fffZ', [Globalization.CultureInfo]::InvariantCulture)
        $xpath = "*[System[Provider[@Name='Microsoft-Windows-Sysmon'] and (EventID=1 or EventID=2 or EventID=5 or EventID=7 or EventID=8 or EventID=12 or EventID=23 or EventID=26) and TimeCreated[@SystemTime >= '$start']]]"
        try {
            $argsForLog = @{ FilterXPath = $xpath; MaxEvents = $MaxEvents + 1; ErrorAction = 'Stop' }
            if ($SysmonXml) {
                $settings = [Xml.XmlReaderSettings]::new()
                $settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
                $settings.MaxCharactersInDocument = 134217728
                $inputReader = [Xml.XmlReader]::Create((Get-Item -LiteralPath $SysmonXml).FullName, $settings)
                try {
                    $xml = [Xml.XmlDocument]::new()
                    $xml.Load($inputReader)
                    foreach ($event in $xml.SelectNodes("//*[local-name()='Event']")) {
                        $system = $event.SelectSingleNode("*[local-name()='System']")
                        if (!$system) { continue }
                        $provider = $system.SelectSingleNode("*[local-name()='Provider']")
                        $id = $system.SelectSingleNode("*[local-name()='EventID']")
                        $timestamp = $system.SelectSingleNode("*[local-name()='TimeCreated']")
                        if (!$provider -or $provider.GetAttribute('Name') -ne 'Microsoft-Windows-Sysmon' -or
                            !$id -or $id.InnerText -notin @('1','2','5','7','8','12','22','23','26') -or !$timestamp) { continue }
                        $time = [DateTimeOffset]::MinValue
                        if (![DateTimeOffset]::TryParse($timestamp.GetAttribute('SystemTime'), [ref]$time) -or $time -lt $Since) { continue }
                        if ($id.InnerText -eq '22') {
                            $number = $system.SelectSingleNode("*[local-name()='EventRecordID']")
                            $recordNumber = if ($number) { $number.InnerText } else { '' }
                            Read-ScriptLookup (Read-SysmonFields $event) $time $recordNumber
                            continue
                        }
                        if ($records.Count -eq $MaxEvents) {
                            Add-Coverage 'Sysmon' 'Partial' "Event limit $MaxEvents reached."
                            break
                        }
                        $number = $system.SelectSingleNode("*[local-name()='EventRecordID']")
                        $records.Add([pscustomobject]@{
                            Id = [int]$id.InnerText; Record = $(if ($number) { $number.InnerText })
                            Time = $time.UtcDateTime.ToString('o'); Fields = Read-SysmonFields $event
                        })
                    }
                } finally { $inputReader.Dispose() }
            } else {
                if ($SysmonEvtx) { $argsForLog.Path = (Get-Item -LiteralPath $SysmonEvtx).FullName }
                else { $argsForLog.LogName = 'Microsoft-Windows-Sysmon/Operational' }
                Get-WinEvent @argsForLog | ForEach-Object {
                    try {
                        if ($records.Count -lt $MaxEvents) {
                            $xml = [xml]$_.ToXml()
                            $records.Add([pscustomobject]@{
                                Id = $_.Id; Record = $_.RecordId; Time = $_.TimeCreated.ToUniversalTime().ToString('o')
                                Fields = Read-SysmonFields $xml.DocumentElement
                            })
                        } else { Add-Coverage 'Sysmon' 'Partial' "Event limit $MaxEvents reached." }
                    } finally { $_.Dispose() }
                }
            }
        } catch { if ($_.FullyQualifiedErrorId -notlike 'NoMatchingEventsFound*') { throw } }
        $launches = @{}
        $created = @{}
        foreach ($record in $records) {
            $f = $record.Fields
            if ($record.Id -ne 1 -or !$f['ProcessGuid']) { continue }
            $created[$f['ProcessGuid']] = $f
            Read-ScriptEvent $record
            if ($f['Image'] -match $CheckData['ArchiveLauncher'] -and
                $f['CommandLine'] -match $CheckData['ArchiveArgument']) {
                $archiveArg = if ($Matches[1]) { $Matches[1] } else { $Matches[2] }
                $archivePath = $null
                try {
                    if ($archiveArg -match '^[a-z]:[\\/]') {
                        $archivePath = [IO.Path]::GetFullPath($archiveArg)
                    } elseif ($f['CurrentDirectory'] -match '^[a-z]:[\\/]' -and ![IO.Path]::IsPathRooted($archiveArg)) {
                        $archivePath = [IO.Path]::GetFullPath([IO.Path]::Combine($f['CurrentDirectory'],$archiveArg))
                    }
                } catch [ArgumentException] { } catch [IO.IOException] { } catch [NotSupportedException] { }
                if ($archivePath -and $matchedArchives.ContainsKey($archivePath)) {
                    Add-Finding 'CandidateJarPath' $CheckData['CandidateFamily'] 'Sysmon 1' $archivePath 'Путь к найденному архиву есть в событии запуска Java. Содержимое на момент запуска неизвестно.' $record.Time '' $record.Record
                } elseif ($archivePath -and ([DateTimeOffset]$record.Time) -le $scanStartedAt) {
                    Find-JavaTrace $archivePath 'Sysmon 1' $f['Image'] $record.Time
                }
            }
            if ($f['Image'] -match ($CheckData['GameImage']) -and $f['CommandLine'] -match ($CheckData['GameCommand'])) {
                [void]$minecraft.Add($f['ProcessGuid'])
            }
            if ($f['Hashes'] -match '(?:^|,)\s*SHA256=([a-f0-9]{64})(?=,|$)') {
                $eventHash = $Matches[1]
                $eventKey = Get-SampleKey $eventHash
                if ($samples.ContainsKey($eventKey)) {
                    $launches[$f['ProcessGuid']] = @{ Hash = $eventHash; Key = $eventKey; Time = $record.Time }
                }
            }
        }
        foreach ($record in $records) {
            $f = $record.Fields
            $hash = ''
            if ($f['Hashes'] -match '(?:^|,)\s*SHA256=([a-f0-9]{64})(?=,|$)') { $hash = $Matches[1] }
            $lookupKey = if ($hash) { Get-SampleKey $hash } else { '' }
            if ($record.Id -eq 1 -and $hash -and $samples.ContainsKey($lookupKey)) {
                $sample = $samples[$lookupKey]
                Add-Finding 'ExecutionObserved' $sample.Family 'Sysmon 1' $f['Image'] $sample.Variant $record.Time $hash $record.Record
            } elseif ($record.Id -eq 1 -and $f['Image']) {
                Find-NameHints ([IO.Path]::GetFileName($f['Image'])) 'Sysmon 1' $f['Image'] $record.Time
            }
            if ($record.Id -eq 7 -and $f['ProcessGuid']) {
                if ($hash -and $samples.ContainsKey($lookupKey)) {
                    $sample = $samples[$lookupKey]
                    $hostContext = Get-HostContext $f['Image'] $created[$f['ProcessGuid']]
                    Add-Finding 'ModuleLoadObserved' $sample.Family 'Sysmon 7' $f['ImageLoaded'] "$($sample.Variant); host: $hostContext; process: $($f['ProcessGuid'])." $record.Time $hash $record.Record
                } elseif ($f['ImageLoaded'] -and $minecraft.Contains($f['ProcessGuid'])) {
                    Find-NameHints ([IO.Path]::GetFileName($f['ImageLoaded'])) 'Sysmon 7' $f['ImageLoaded'] $record.Time
                }
            }
            if ($record.Id -eq 8 -and $f['TargetProcessGuid']) {
                $targetContext = Get-HostContext $f['TargetImage'] $created[$f['TargetProcessGuid']]
                $detail = "Target $targetContext; process $($f['TargetProcessGuid']); start module $($f['StartModule'])."
                if ($f['SourceProcessGuid'] -and $launches.ContainsKey($f['SourceProcessGuid']) -and
                    [string]::CompareOrdinal($launches[$f['SourceProcessGuid']].Time, $record.Time) -le 0) {
                    $sourceHash = $launches[$f['SourceProcessGuid']].Hash
                    $sample = $samples[$launches[$f['SourceProcessGuid']].Key]
                    Add-Finding 'KnownSampleRemoteThread' $sample.Family 'Sysmon 1 + 8' $f['SourceImage'] "$($sample.Variant). $detail" $record.Time $sourceHash $record.Record
                } elseif ($minecraft.Contains($f['TargetProcessGuid'])) {
                    Add-Finding 'Review' 'Remote thread in Minecraft' 'Sysmon 8' $f['SourceImage'] $detail $record.Time '' $record.Record
                }
            }
            if ($record.Id -in @(23,26)) {
                $area = Get-DeletionArea ([string]$f['TargetFilename'])
                if ($area) {
                    Add-Finding 'DeletionObserved' $area "Sysmon $($record.Id)" $f['TargetFilename'] "Deleting process: $($f['Image'])" $record.Time '' $record.Record
                }
            }
            if ($record.Id -eq 2 -and (Get-DeletionArea ([string]$f['TargetFilename'])) -eq 'Prefetch' -and
                $f['PreviousCreationUtcTime'] -and $f['CreationUtcTime'] -and $f['PreviousCreationUtcTime'] -ne $f['CreationUtcTime']) {
                Add-Finding 'PrefetchTimeChanged' 'Prefetch' 'Sysmon 2' $f['TargetFilename'] "Процесс $($f['Image']) изменил время создания: $($f['PreviousCreationUtcTime']) → $($f['CreationUtcTime'])." $record.Time '' $record.Record
            }
        }
        Read-MinecraftSequence $records $minecraft
        if (!$SysmonXml) { Read-ReferenceLookups $argsForLog $start }
        foreach ($lookup in ($scriptLookups.Values | Sort-Object Time,Record)) {
            Add-Finding 'CandidateScriptDns' $CheckData['CandidateFamily'] 'Sysmon 22' $lookup.Image 'Python запросил доменное имя из образца. Эта запись не подтверждает скачивание файла или инжект.' $lookup.Time.UtcDateTime.ToString('o') '' $lookup.Record
        }
        $ids = ($records | Group-Object Id | ForEach-Object { "$($_.Name)=$($_.Count)" }) -join ', '
        Add-Coverage 'Sysmon' 'Read' "Event counts in the time window: $ids. Zero events cannot establish whether logging was enabled."
    } catch { Add-Coverage 'Sysmon' 'Unavailable' $_.Exception.Message }
} else { Add-Coverage 'Sysmon' 'NotRequested' 'Supply a Sysmon EVTX or explicitly select live Sysmon.' }
$liveNetworkFailure = ''
if ($LiveArtifacts -and !$NetworkUsageCsv) {
    $liveNetworkFailure = 'Поместите актуальный NetworkUsages.csv в Tools или Tools\SrumECmd перед проверкой.'
}
if ($NetworkUsageCsv) {
    try {
        if ($ReportProgress) { Write-Progress -Activity 'Проверка' -Status 'Чтение использования интернета (SRUM)' -PercentComplete 77 }
        $latestUsage = @{}
        $totalRows = 0
        $validRows = 0
        $limitReached = $false
        $culture = [Globalization.CultureInfo]::InvariantCulture
        $styles = [Globalization.DateTimeStyles]::AssumeUniversal
        foreach ($row in (Import-Csv -LiteralPath $NetworkUsageCsv | Select-Object -First ($MaxEvents + 1))) {
            if ($totalRows -eq $MaxEvents) { $limitReached = $true; break }
            $totalRows++
            $app = Get-Value $row @('ExeInfo','Application','AppName','Path')
            $stamp = Get-Value $row @('TimestampUtc','Timestamp')
            $sent = [uint64]0
            $received = [uint64]0
            $time = [DateTimeOffset]::MinValue
            if (!$app -or ![DateTimeOffset]::TryParse($stamp,$culture,$styles,[ref]$time) -or
                ![uint64]::TryParse((Get-Value $row 'BytesSent'),[ref]$sent) -or
                ![uint64]::TryParse((Get-Value $row @('BytesRecvd','BytesReceived')),[ref]$received)) { continue }
            $validRows++
            if ($time -lt $Since -or $time -gt $scanStartedAt -or ($sent -eq 0 -and $received -eq 0)) { continue }
            if (!$latestUsage.ContainsKey($app) -or $time -gt $latestUsage[$app].Time) {
                $latestUsage[$app] = @{Time=$time; Sent=$sent; Received=$received}
            }
        }
        # Attach traffic only to a full path already confirmed by inspecting the file.
        foreach ($finding in $findings) {
            if ($finding.Status -notin @('VerifiedClientContent','KnownSample') -or !$latestUsage.ContainsKey($finding.Path)) { continue }
            $usage = $latestUsage[$finding.Path]
            $finding.Evidence += " SRUM по тому же пути: $($usage.Time.UtcDateTime.ToString('o')), отправлено $($usage.Sent) байт, получено $($usage.Received) байт. Содержимое файла на дату записи не установлено."
        }
        foreach ($app in ($latestUsage.Keys | Sort-Object)) {
            $usage = $latestUsage[$app]
            $name = ($app -split '[\\/]')[-1]
            $context = ". За интервал SRUM отправлено $($usage.Sent) байт, получено $($usage.Received) байт."
            Find-NameHints $name 'SRUM · использование интернета' $app $usage.Time.UtcDateTime.ToString('o') $context
        }
        $state = if (!$validRows) { 'Unavailable' } elseif ($limitReached -or $validRows -lt $totalRows) { 'Partial' } else { 'Read' }
        Add-Coverage 'SRUM' $state "Строк прочитано: $validRows из $totalRows. Достигнут лимит: $limitReached."
    } catch { Add-Coverage 'SRUM' 'Unavailable' $_.Exception.Message }
} elseif ($liveNetworkFailure) { Add-Coverage 'SRUM' 'Unavailable' $liveNetworkFailure }
else { Add-Coverage 'SRUM' 'NotRequested' 'Выберите экспорт NetworkUsages.csv.' }
if ($LiveArtifacts) {
    if ($ReportProgress) { Write-Progress -Activity 'Проверка' -Status 'Проверка Prefetch и журнала NTFS' -PercentComplete 84 }
    try {
        $files = @(Get-ChildItem -LiteralPath $PrefetchPath -File -Filter '*.pf' -ErrorAction Stop)
        foreach ($pf in $files) {
            if ($pf.Name -match '^(.+)-[0-9A-F]{8}\.pf$') {
                Find-NameHints $Matches[1] 'Prefetch' $pf.FullName '' '. Название взято из записи Prefetch.'
            }
        }
        Add-Coverage 'Prefetch' 'Read' "Прочитано записей по имени: $($files.Count)."
        Read-JavaPrefetchTraces $files
    } catch { Add-Coverage 'Prefetch' 'Unavailable' $_.Exception.GetBaseException().Message }
    $launcherLog = if ($env:LOCALAPPDATA) { Join-Path $env:LOCALAPPDATA 'Temp\JavaLauncher.log' }
    if ($launcherLog -and [IO.File]::Exists($launcherLog)) { Read-JavaLauncherLog $launcherLog }
    else { Add-Coverage 'JavaLauncher.log' 'Unavailable' 'Файл журнала в локальной папке Temp не найден.' }
    try {
        $count = 0
        $parsed = 0
        foreach ($line in (Get-Content -LiteralPath $PcaLaunchPath | Select-Object -First ($MaxEvents + 1))) {
            $count++
            if ($count -gt $MaxEvents) { break }
            $parts = $line.Split('|')
            if ($parts.Length -ne 2 -or $parts[0] -notmatch '^(?:[a-zA-Z]:\\|\\\\)') { continue }
            $time = [DateTimeOffset]::MinValue
            if (![DateTimeOffset]::TryParseExact($parts[1].Trim(),[string[]]@('yyyy-MM-dd HH:mm:ss.FFFFFFF','yyyy-MM-dd HH:mm:ss'),[Globalization.CultureInfo]::InvariantCulture,[Globalization.DateTimeStyles]::AssumeUniversal,[ref]$time)) { continue }
            $parsed++
            if ($time -lt $Since) { continue }
            Find-NameHints ([IO.Path]::GetFileName($parts[0])) 'PCA · запуск программы' $parts[0] $time.UtcDateTime.ToString('o')
        }
        $state = if ($parsed -lt $count) { 'Partial' } else { 'Read' }
        Add-Coverage 'PCA' $state "Записей с распознанным временем UTC: $parsed."
    } catch { Add-Coverage 'PCA' 'Unavailable' $_.Exception.GetBaseException().Message }
    $currentSid = [Security.Principal.WindowsIdentity]::GetCurrent().User.Value
    foreach ($service in @('bam','dam')) {
        try {
            $prefix = "HKLM:\SYSTEM\CurrentControlSet\Services\$service"
            $keys = @((Join-Path $prefix "State\UserSettings\$currentSid"),(Join-Path $prefix "UserSettings\$currentSid"))
            $keyPath = $keys | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
            if (!$keyPath) { Add-Coverage $service.ToUpperInvariant() 'Unavailable' 'Для текущего пользователя нет доступной ветки.'; continue }
            $key = Get-Item -LiteralPath $keyPath
            try {
                $count = 0
                foreach ($path in $key.GetValueNames()) {
                    if ($path -notmatch '^\\Device\\') { continue }
                    $value = $key.GetValue($path)
                    if ($value -isnot [byte[]] -or $value.Length -lt 8) { continue }
                    $fileTime = [BitConverter]::ToInt64($value,0)
                    if ($fileTime -le 0 -or $fileTime -gt 2650467743999999999) { continue }
                    $time = [DateTime]::FromFileTimeUtc($fileTime)
                    $count++
                    if ($time -lt $Since.UtcDateTime) { continue }
                    Find-NameHints ([IO.Path]::GetFileName($path)) ($service.ToUpperInvariant()+' · запуск программы') $path $time.ToString('o')
                }
                Add-Coverage $service.ToUpperInvariant() 'Read' "Прочитано записей текущего пользователя: $count."
            } finally { $key.Dispose() }
        } catch { Add-Coverage $service.ToUpperInvariant() 'Unavailable' $_.Exception.GetBaseException().Message }
    }
    foreach ($service in ($CheckData['Services'])) {
        $key = "HKLM:\SYSTEM\CurrentControlSet\Services\$service"
        try {
            $startType = Get-ItemPropertyValue -LiteralPath $key -Name Start -ErrorAction Stop
            if ($startType -notin @(0,1,2,3,4)) {
                Add-Coverage "Служба · $service" 'Partial' 'Не удалось определить тип запуска.'
                continue
            }
            if ($startType -eq 4) {
                Add-Finding 'PolicyServiceDisabled' $service 'Настройки служб Windows' $key 'Тип запуска отключён (Start=4).'
            }
            $setting = if ($startType -eq 4) { 'Отключена' } else { 'Запуск разрешён' }
            Add-Coverage "Служба · $service" 'Read' $setting
        } catch { Add-Coverage "Служба · $service" 'Unavailable' 'Ветка службы или тип запуска недоступны.' }
    }
    foreach ($log in @(@('Security',1102,'Microsoft-Windows-Eventlog'),@('System',104,'Microsoft-Windows-Eventlog'))) {
        try {
            $filter = @{ LogName=$log[0]; Id=$log[1]; ProviderName=$log[2]; StartTime=$Since.LocalDateTime }
            $removed = @(Get-WinEvent -FilterHashtable $filter -MaxEvents 200 -ErrorAction Stop)
            foreach ($event in $removed) {
                Add-Finding 'Review' 'Очистка журнала' 'Журналы Windows' '' "Канал $($log[0]), событие $($event.Id)." $event.TimeCreated.ToUniversalTime().ToString('o') '' $event.RecordId
            }
            $state = if ($removed.Count -eq 200) { 'Partial' } else { 'Read' }
            Add-Coverage ("Очистка · "+$log[0]) $state "Событий очистки за период: $($removed.Count)."
        } catch {
            if ($_.FullyQualifiedErrorId -like 'NoMatchingEventsFound*') { Add-Coverage ("Очистка · "+$log[0]) 'Read' 'Событий очистки за период нет.' }
            else { Add-Coverage ("Очистка · "+$log[0]) 'Unavailable' $_.Exception.GetBaseException().Message }
        }
    }
    $volumes = @($env:SystemDrive)
    $prefetchId = ''
    try { $prefetchId = [LocalJournal]::DirectoryId($PrefetchPath) }
    catch { Add-Coverage 'Папка Prefetch · NTFS' 'Unavailable' $_.Exception.GetBaseException().Message }
    $prefetchVolume = [IO.Path]::GetPathRoot($PrefetchPath).TrimEnd('\')
    foreach ($path in @($MinecraftProfile)+@($FileRoot)) {
        if ($path -match '^[a-zA-Z]:\\') { $volumes += $path.Substring(0,2) }
    }
    foreach ($volume in ($volumes | Sort-Object -Unique)) {
        try {
            $count = 0
            $reportedNames = @{}
            foreach ($entry in ([LocalJournal]::Read($volume) | Select-Object -First $MaxEvents)) {
                $count++
                if ($entry.Time -lt $Since.UtcDateTime) { continue }
                $stamp = $entry.Time.ToString('o')
                $location = "$volume · $($entry.Name)"
                $note = ". Запись USN $($entry.Usn), причина 0x$('{0:X}' -f $entry.Reason)."
                if ($prefetchId -and $volume -eq $prefetchVolume -and $entry.ParentId -eq $prefetchId -and $entry.Name -like '*.pf') {
                    $change = Get-PrefetchChange $entry.Reason
                    if ($change) {
                        Add-Finding $change 'Prefetch' 'Журнал NTFS' (Join-Path $PrefetchPath $entry.Name) $note $stamp '' $entry.Usn
                    }
                    continue
                }
                if (!$reportedNames.ContainsKey($entry.Name) -and $entry.Name -match '\.(exe|dll|jar|zip|rar|7z|png|mp4|svg)$') {
                    Find-NameHints $entry.Name 'Журнал NTFS' $location $stamp $note
                    $reportedNames[$entry.Name] = $true
                }
                if (($entry.Reason -band 0x200) -and $entry.Name -match '(?:-[0-9A-F]{8}\.pf$|^\$[IR][A-Z0-9]{6}(?:\.|$))') {
                    Add-Finding 'Review' 'Удалённая запись' 'Журнал NTFS' $location "Имя похоже на запись Prefetch или корзины. Сверьте полный путь.$note" $stamp '' $entry.Usn
                }
            }
            Add-Coverage 'Журнал NTFS' 'Partial' "$volume · проверено записей: $count. Читается до 32 МиБ хвоста журнала."
        } catch { Add-Coverage 'Журнал NTFS' 'Unavailable' "$volume · $($_.Exception.GetBaseException().Message)" }
    }
}
if ($JournalTraceCsv) {
    if ($ReportProgress) { Write-Progress -Activity 'Проверка' -Status 'Чтение экспорта JournalTrace' -PercentComplete 88 }
    try {
        $total = 0
        $usable = 0
        Import-Csv -LiteralPath $JournalTraceCsv | ForEach-Object {
            $total++
            $path = Get-Value $_ @('Full Path','FullPath','Path','File Path')
            $reason = Get-Value $_ @('Reason','Reasons','Change Reason','USN Reason','Action')
            if ($path -match '^(?:[a-z]:\\|\\\\\?\\|\\Device\\)' -and $reason) {
                $usable++
                $isDelete = $reason -match '(?i)(?:^|[^a-z])(?:USN_REASON_)?FILE[ _-]?DELETE(?:$|[^a-z])|^(?:Deleted|File Deleted)$'
                $mask = [uint32]0
                if ($reason -match '^0x([a-f0-9]{1,8})$') { $mask = [Convert]::ToUInt32($Matches[1],16) }
                elseif ($reason -match '^\d{1,10}$') { [void][uint32]::TryParse($reason,[ref]$mask) }
                if ($mask -band 0x200) { $isDelete = $true }
                $area = Get-DeletionArea $path
                $status = if ($isDelete -and $area) { 'DeletionObserved' }
                          elseif ($area -eq 'Prefetch') { Get-PrefetchChange $mask }
                if (!$status -and $area -eq 'Prefetch') {
                    if ($reason -match '(?i)RENAME[ _-]?(?:OLD[ _-]?NAME|NEW[ _-]?NAME|D)?\b') { $status = 'PrefetchRenamed' }
                    elseif ($reason -match '(?i)REPARSE[ _-]?POINT[ _-]?CHANGE') { $status = 'PrefetchReparseChanged' }
                    elseif ($reason -match '(?i)BASIC[ _-]?INFO[ _-]?CHANGE') { $status = 'PrefetchAttributesChanged' }
                }
                if ($status) {
                    $rawTime = Get-Value $_ @('TimestampUtc','Timestamp','Time','Date & Time')
                    $time = [DateTimeOffset]::MinValue
                    if ($rawTime -match '(?:Z|[+-]\d\d:\d\d)$' -and
                        [DateTimeOffset]::TryParse($rawTime, [ref]$time) -and $time -lt $Since) { return }
                    $usn = Get-Value $_ @('USN','Update Sequence Number')
                    if ($status -eq 'DeletionObserved' -and $time -eq [DateTimeOffset]::MinValue) { $status = 'DeletionTimeUnverified' }
                    Add-Finding $status $area 'JournalTrace' $path "Запись USN: $reason." $rawTime '' $usn
                }
            }
        }
        $state = if (!$total -or $total -eq $usable) { 'Read' } else { 'Partial' }
        Add-Coverage 'JournalTrace' $state "$usable/$total rows contained a full path and reason."
    } catch { Add-Coverage 'JournalTrace' 'Unavailable' $_.Exception.Message }
} else { Add-Coverage 'JournalTrace' 'NotRequested' 'No CSV supplied.' }
if ($JournalBeforeCsv) {
    try {
        $snapshots = @()
        foreach ($file in @($JournalBeforeCsv, $JournalAfterCsv)) {
            $volumes = @{}
            foreach ($row in (Import-Csv -LiteralPath $file)) {
                $volume = Get-Value $row 'VolumeId'
                $journal = Get-Value $row 'JournalId'
                if (!$volume -or !$journal -or $volumes.ContainsKey($volume)) { throw "Invalid or duplicate snapshot row in $file." }
                $volumes[$volume] = $journal
            }
            $snapshots += $volumes
        }
        $overlap = 0
        foreach ($volume in $snapshots[1].Keys) {
            if ($snapshots[0].ContainsKey($volume)) {
                $overlap++
                if ($snapshots[0][$volume] -ne $snapshots[1][$volume]) {
                    Add-Finding 'JournalChanged' 'USN Journal' 'Snapshot comparison' $volume "Journal ID changed from $($snapshots[0][$volume]) to $($snapshots[1][$volume])."
                }
            }
        }
        $state = if ($overlap) { 'Read' } else { 'Partial' }
        Add-Coverage 'USN snapshots' $state "Compared journal IDs for $overlap matching volume identities."
    } catch { Add-Coverage 'USN snapshots' 'Unavailable' $_.Exception.Message }
}
$deletions = @($findings | Where-Object Status -eq 'DeletionObserved')
foreach ($group in ($deletions | Group-Object Family)) {
    $bucket = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    $startsAt = [DateTimeOffset]::MinValue
    foreach ($event in ($group.Group | Sort-Object { [DateTimeOffset]$_.Time })) {
        $time = [DateTimeOffset]$event.Time
        if ($time -gt $startsAt.AddMinutes(($CheckData['DeletionMinutes']))) {
            $bucket.Clear()
            $startsAt = $time
        }
        if ($bucket.Add($event.Path) -and $bucket.Count -eq ($CheckData['DeletionCount'])) {
            Add-Finding 'DeletionCluster' $group.Name 'Timeline' '' ($CheckData['ClusterMessage']) $startsAt.UtcDateTime.ToString('o')
        }
    }
}
# Keep cleanup policy independent of the historical search window.
$recentEvidence = $scanStartedAt.AddMinutes(-[int]$CheckData['RecentJournalMinutes'])
if ($records.Count -gt 0) {
    foreach ($record in $records) {
        $at = [DateTimeOffset]$record.Time
        if ($at -lt $recentEvidence -or $at -gt $scanStartedAt) { continue }
        $f = $record.Fields
        if ($record.Id -eq 1 -and $f['Image'] -match '(?i)\\(?:System32|SysWOW64)\\fsutil\.exe$' -and
            $f['CommandLine'] -match '(?i)^\s*(?:"[^"]+"|\S+)\s+usn\s+deletejournal\s+(?:/[dn]\s+)?"?[a-z]:"?(?:\s+/[dn])?\s*$' -and
            $f['CommandLine'] -match '(?i)(?:^|\s)/[dn](?=\s|$)') {
            Add-Finding 'RecentUsnDeleteCommand' 'USN Journal' 'Sysmon 1' $f['Image'] ("Запуск команды удаления журнала USN. Событие не показывает результат команды. " + $f['CommandLine']) $record.Time '' $record.Record
        }
        if ($record.Id -eq 12 -and $f['EventType'] -eq 'DeleteKey' -and
            $f['TargetObject'] -match '(?i)^(?:HKU\\S-1-[\d-]+(?:_Classes)?|HKCU)\\(?:Software\\Classes\\)?(?:Local Settings\\Software\\Microsoft\\Windows\\Shell|Software\\Microsoft\\Windows\\Shell(?:NoRoam)?)\\(?:BagMRU|Bags)$') {
            Add-Finding 'RecentShellBagsCleanup' 'ShellBags' 'Sysmon 12' $f['TargetObject'] ("Удалён корневой раздел ShellBags. Процесс: " + $f['Image']) $record.Time '' $record.Record
        }
    }
}
# $I and $R for the same item count once. Never mix volumes or users.
$recycleGroups = @{}
$recentRecycle = $scanStartedAt.AddMinutes(-[int]$CheckData['RecentRecycleMinutes'])
foreach ($event in ($deletions | Where-Object Family -eq 'Recycle Bin' | Sort-Object Time)) {
    $at = [DateTimeOffset]::MinValue
    if (![DateTimeOffset]::TryParse($event.Time,[ref]$at) -or $at -lt $recentRecycle -or $at -gt $scanStartedAt) { continue }
    if ($event.Path -notmatch '(?i)^(?<folder>.+\\\$Recycle\.Bin\\S-1-[\d-]+)\\\$[IR](?<id>[a-z0-9]{6})(?:\.[^\\]+)?$') { continue }
    $folder = $Matches['folder']
    $id = $Matches['id']
    if (!$recycleGroups.ContainsKey($folder)) { $recycleGroups[$folder] = @{} }
    $items = $recycleGroups[$folder]
    foreach ($previous in @($items.Keys)) {
        if ($items[$previous] -lt $at.AddMinutes(-[int]$CheckData['RecycleWindowMinutes'])) { $items.Remove($previous) }
    }
    $items[$id] = $at
    if ($items.Count -ge $CheckData['RecycleItemCount']) {
        Add-Finding 'RecentRecycleCleanup' 'Recycle Bin' 'Recycle Bin · журнал событий' $folder 'За две минуты удалены записи как минимум трёх разных объектов корзины.' $event.Time
        $items.Clear()
    }
}
[pscustomobject]@{ SinceUtc = $Since.UtcDateTime.ToString('o'); Findings = $findings.ToArray(); Coverage = $coverage.ToArray() }

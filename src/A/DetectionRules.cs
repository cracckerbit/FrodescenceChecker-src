using System;
using System.Collections;
using System.Globalization;

namespace A;

internal static class DetectionRules
{
	internal static Hashtable Method_130_A()
	{
		Hashtable hashtable = new Hashtable(StringComparer.Ordinal);
		hashtable.Add("AdditionalLabel", "Mhub");
		hashtable.Add("AdditionalVariant", "Original sample supplied by the operator");
		hashtable.Add("Aliases", new string[12][]
		{
			new string[2]
			{
				"Rage-клиенты",
				"nursultan|nurik|dimasik|димасик|wex[ ._-]*side|вексайд|expensive|экспенсив|haruka|venus[ ._-]*client|impact[ ._-]*client"
			},
			new string[2]
			{
				"Delta",
				"(?:delta|д[еэ]льта)[ ._\\-–—]*(?:loader|launcher|client|dlc|лоадер|лаунчер|клиент)(?:[ ._-]*v?\\d+(?:[._-]\\d+)*)?(?:[ ._-]+(?:x64|x86|win64|win32))?(?:\\s*\\(\\d{1,4}\\))*(?![а-яё])|^(?:delta|д[еэ]льта)(?:[ ._-]*v?\\d+(?:[._-]\\d+)*)?(?:[ ._-]+(?:x64|x86|win64|win32))?(?:\\s*\\(\\d{1,4}\\))*(?=\\.(?:exe|jar|dll|zip|rar|7z|lnk)(?:\\.|$))"
			},
			new string[2]
			{
				"Zenith",
				"zenith?[ ._-]*(?:client|loader|launcher|dlc|protected)|^zenith?(?=$|\\.(?:exe|jar|dll|zip|rar|7z)(?:\\.|$)|[ ._(-]*v?\\d)"
			},
			new string[2]
			{
				"Proxy: Takker",
				"takker"
			},
			new string[2]
			{
				"Proxy: Xameleon",
				"xameleon"
			},
			new string[2]
			{
				"Proxy: Faker",
				"faker[ ._-]*(?:proxy|client|standard|custom)"
			},
			new string[2]
			{
				"Proxy: Mioxy",
				"mioxy"
			},
			new string[2]
			{
				"Doomsday",
				"doomsday"
			},
			new string[2]
			{
				"SamPois",
				"sam[ ._-]*pois"
			},
			new string[2]
			{
				"Mhub",
				"mhub"
			},
			new string[2]
			{
				"SystemDLC",
				"system[ ._-]*dlc"
			},
			new string[2]
			{
				"Mod candidate",
				"liquidbounce|wurst|extended[ ._-]*hitbox|cat[ ._-]*lean|nexon[ ._-]*client|auto[ ._-]*attack|auto[ ._-]*buy"
			}
		});
		hashtable.Add("ArchiveArgument", "(?i)(?:^|\\s)-jar\\s+(?:\"([^\"]+)\"|([^\\s\"]+))(?=\\s|$)");
		hashtable.Add("ArchiveLauncher", "(?i)\\\\javaw?\\.exe$");
		hashtable.Add("AsciiMarkers", new string[2]
		{
			"Loader Mapper.dll\u0000",
			"LoaderMapperRun\u0000"
		});
		hashtable.Add("CandidateFamily", "Aurora DLC");
		hashtable.Add("CandidateLengths", new int[3]
		{
			int.Parse("2485028", CultureInfo.InvariantCulture),
			int.Parse("8930304", CultureInfo.InvariantCulture),
			int.Parse("30685668", CultureInfo.InvariantCulture)
		});
		hashtable.Add("ClassPairLabel", "Doomsday");
		hashtable.Add("ClassPath", "net/minecraft/util/math/axisalignedbb");
		hashtable.Add("ClientLabel", "Rage-клиенты");
		hashtable.Add("ClientName", "^(?<product>nursultan|nurik|dimasik|димасик|wex[ ._-]*side|вексайд|expensive|экспенсив)(?:[ ._-]*(?:loader|client|launcher))?(?:[ ._-]+v?\\d[\\w. -]*)?\\.(?:exe|jar)(?:\\.disabled)?$");
		hashtable.Add("ClusterMessage", "At least three distinct paths had recorded deletions within two minutes.");
		hashtable.Add("DeletionCount", int.Parse("3", CultureInfo.InvariantCulture));
		hashtable.Add("DeletionMinutes", int.Parse("2", CultureInfo.InvariantCulture));
		hashtable.Add("Display", "^(?:delta|д[еэ]льта)[ ._\\-–—]*(?:loader|launcher|client|dlc|лоадер|лаунчер|клиент)(?:[ ._-]*v?\\d+(?:[._-]\\d+)*)?(?:[ ._-]+(?:x64|x86|win64|win32))?(?:\\s*\\(\\d{1,4}\\))*(?:\\.(?:exe|jar)(?:\\.disabled)?)?$");
		hashtable.Add("ElevatedPattern", "\\\\(?:notepad|steam)\\.exe$");
		hashtable.Add("EntryOne", "net/java/s.class");
		hashtable.Add("EntryTwo", "net/java/f.class");
		hashtable.Add("GameCommand", "(?i)(?:^|[\\s\"])(?:net\\.minecraft\\.client\\.main\\.Main|net\\.fabricmc\\.loader\\.(?:impl\\.)?launch\\.knot\\.KnotClient|org\\.quiltmc\\.loader\\.impl\\.launch\\.knot\\.KnotClient)(?:[\\s\"]|$)|(?:^|\\s)--launchTarget\\s+(?:forgeclient|neoforgeclient)(?:\\s|$)");
		hashtable.Add("GameImage", "\\\\javaw?\\.exe$");
		hashtable.Add("IndexQuery", "file: ext:exe;dll;jar;zip;rar;7z;png;mp4;svg;disabled;lnk <zenith|zenit-launcher|nursultan|nurik|dimasik|димасик|wexside|вексайд|expensive|экспенсив|delta|дельта|дэлта|doomsday>");
		hashtable.Add("InteractiveName", "Python IDLE");
		hashtable.Add("InteractivePattern", "(?:^|[\\s\"\\\\])idlelib(?:[.\\s\"\\\\]|$)");
		hashtable.Add("LengthMessage", "Размер DLL совпал с образцом Mhub ({0} байт). Требуется ручная проверка.");
		hashtable.Add("LibraryLengths", new int[5]
		{
			int.Parse("9400174", CultureInfo.InvariantCulture),
			int.Parse("30720", CultureInfo.InvariantCulture),
			int.Parse("1121972", CultureInfo.InvariantCulture),
			int.Parse("1969113", CultureInfo.InvariantCulture),
			int.Parse("2099548", CultureInfo.InvariantCulture)
		});
		hashtable.Add("LoaderPublishers", new string[3]
		{
			"IP Kayukin Gleb Anatolievich",
			"AEZA INTERNATIONAL LTD",
			"Вадим Бугера"
		});
		hashtable.Add("MarkerLabel", "Horizon loader");
		hashtable.Add("MarkerMessage", "Three loader markers match the supplied Mhub samples; verify product attribution.");
		hashtable.Add("MaxJar", int.Parse("10485760", CultureInfo.InvariantCulture));
		hashtable.Add("MinJar", int.Parse("21504", CultureInfo.InvariantCulture));
		hashtable.Add("ModContentRule", new string[3]
		{
			"baritone",
			"baritone/api/BaritoneAPI.class",
			"baritone/api/IBaritone.class"
		});
		hashtable.Add("ModLabel", "Mod candidate");
		hashtable.Add("Mods", new string[8]
		{
			"liquidbounce",
			"wurst",
			"extendedhitbox",
			"catlean",
			"nexonclient",
			"autoattack",
			"autobuy",
			"baritone"
		});
		hashtable.Add("OtherRuntimeName", " (Node.js)");
		hashtable.Add("OtherRuntimePattern", "\\\\node\\.exe$");
		hashtable.Add("PackageMember", "to.bin");
		hashtable.Add("PackageParts", new string[3][]
		{
			new string[3]
			{
				"Main.class",
				"11273",
				"624023236F61E5500B5D55A9F3E47AF491F7E8249F93AC9F563E96448349BD60"
			},
			new string[3]
			{
				"Main$K32.class",
				"1224",
				"452337068267ED9BE08291F54FBAA94D7980F54CE09F54FA716C1607F3CABE7A"
			},
			new string[3]
			{
				"Main$Pe.class",
				"512",
				"D9E28E3EB6652D5A98CB66A8E9824EE88CC5FBE62C7A2CF213B37CA4F034C1EC"
			}
		});
		hashtable.Add("Parent", "^\\.?(?:delta|д[еэ]льта)(?:[ ._\\-–—]*(?:loader|launcher|client|dlc|лоадер|лаунчер|клиент))?(?:[ ._-]*v?\\d+(?:[._-]\\d+)*)?(?:[ ._-]+(?:x64|x86|win64|win32))?(?:\\s*\\(\\d{1,4}\\))*$");
		hashtable.Add("PreviousLength", int.Parse("9400174", CultureInfo.InvariantCulture));
		hashtable.Add("ProductLabel", "Delta");
		hashtable.Add("Program", "^(?:loader|launcher|client|dlc|лоадер|лаунчер|клиент)(?:[ ._-]*v?\\d+(?:[._-]\\d+)*)?(?:[ ._-]+(?:x64|x86|win64|win32))?(?:\\s*\\(\\d{1,4}\\))*\\.(?:exe|jar)(?:\\.disabled)?$");
		hashtable.Add("ProgramLengths", new int[2]
		{
			int.Parse("27833856", CultureInfo.InvariantCulture),
			int.Parse("8652288", CultureInfo.InvariantCulture)
		});
		hashtable.Add("RecentJournalMinutes", int.Parse("120", CultureInfo.InvariantCulture));
		hashtable.Add("RecentRecycleMinutes", int.Parse("20", CultureInfo.InvariantCulture));
		hashtable.Add("RecycleItemCount", int.Parse("3", CultureInfo.InvariantCulture));
		hashtable.Add("RecycleWindowMinutes", int.Parse("2", CultureInfo.InvariantCulture));
		hashtable.Add("ReferenceLengths", new int[3]
		{
			int.Parse("1121972", CultureInfo.InvariantCulture),
			int.Parse("1969113", CultureInfo.InvariantCulture),
			int.Parse("2099548", CultureInfo.InvariantCulture)
		});
		hashtable.Add("RuntimeName", "Python");
		hashtable.Add("RuntimePattern", "\\\\pythonw?(?:\\d+(?:\\.\\d+)?)?\\.exe$");
		hashtable.Add("Samples", new string[19][]
		{
			new string[3]
			{
				"1745B62250E64B6EC306489F95DDC6B5DB70AB3EE4B7EB2AC1B3A5697A6D7221",
				"Mhub",
				"Crack"
			},
			new string[3]
			{
				"CEB7699C61DDE766529B3C0AFB3E214923F041ABA79D5256206C72065A8CF036",
				"SystemDLC",
				"Crack"
			},
			new string[3]
			{
				"2E5234C1BE7607DFB8EB0DEA3552DD460AFF93CB02F84A5633ADE9AE61373F89",
				"Doomsday",
				"Known JAR"
			},
			new string[3]
			{
				"54FFCF4C9F7D9753D731FA2E20A2558069C4FA4B9F94A56C8D0C1403DBFDCE21",
				"Doomsday",
				"Known JAR"
			},
			new string[3]
			{
				"C142EA314B9F3C1EB029FE41D387599A9290887A29A3ABE9BB64CF54F7738F8A",
				"Doomsday",
				"Known JAR"
			},
			new string[3]
			{
				"F2AB4D84C1893DD1388EB8A5D265DA8AFBC0BA8A6C9C0E8ECC80799195696E74",
				"Doomsday",
				"Known JAR"
			},
			new string[3]
			{
				"A4CB59C50E3D7434C874F411C2CEED304BDF662422F8D2C87523B91AC05FD393",
				"Doomsday",
				"Known JAR"
			},
			new string[3]
			{
				"2E32ABF106E01FF4316A6BBAEBF385E41367E007442C63C2EE26952D34D91DBF",
				"Expensive",
				"Known EXE"
			},
			new string[3]
			{
				"605C16C63EF4242BF0B45E7083960F2B4B4DF4D2273F50E9D0F3DEE84DE359AD",
				"Velka Launcher",
				"Known EXE"
			},
			new string[3]
			{
				"F18FB0FD73B9ABB2F07F83C3DC14BC5FD902189EF6A03F46D5BCAA38F1841362",
				"Extended Hitbox",
				"Known JAR"
			},
			new string[3]
			{
				"936C4064329667BA951599723B34DC413864FFB9CE059D86DBCD0519489F2D01",
				"CatLean",
				"Known JAR"
			},
			new string[3]
			{
				"2796FA8E9C6ACCDD8CE580A66F0581BFBB689BD1FB91AE2C7FF369EF9435F0C0",
				"NexonClient",
				"Known JAR"
			},
			new string[3]
			{
				"B2531054203CBE9A9CDE81ACC42C71F8A3E755D57420CE3D88BB863013530338",
				"Zenith",
				"Known client JAR"
			},
			new string[3]
			{
				"13B5AC6F66D43BA61BA25A748E08ACB602BD41558D72F8DEA821DA18858056FE",
				"Mhub",
				"Original sample supplied by the operator"
			},
			new string[3]
			{
				"D3836E0EF71DE2A51A7A2C7B58845D98DE35CEF1DBDB37DF5235A2D4D2205BA4",
				"Mhub",
				"Original sample supplied by the operator"
			},
			new string[3]
			{
				"10FBD24D54F61E42F3852945BEC01B8DA3A9D499C7CF7BBF722FD740D1CCF4CB",
				"Mhub",
				"Original sample supplied by the operator"
			},
			new string[3]
			{
				"98E3FB1D57390F65EFE2D4575856EAED07C3E81AE239E3EA9F43F29F3C4EB5E6",
				"Aurora DLC",
				"DLL · точное совпадение с присланным образцом"
			},
			new string[3]
			{
				"81A128EA42F0275014C534143FC4B93CAC62800505EA3A2DB0FC9E721D1599D2",
				"Aurora DLC",
				"JAR · точное совпадение с присланным образцом"
			},
			new string[3]
			{
				"E49893FEA669E188F87B1646D4C725F7D5349265250034A8D1D2F231F5161C7C",
				"Aurora DLC",
				"JAR · точное совпадение с присланным образцом"
			}
		});
		hashtable.Add("ScriptHost", "send.legit.monster");
		hashtable.Add("ScriptInvocation", "^\\s*(?:\"[^\"\\r\\n]+\"|[^\\s\"]+)\\s+(?:(?:-[BbEhiIOPqRsStuvVx]+|-[23](?:\\.\\d+)?(?:-32|-64)?|-(?:X|W)\\s*(?:\"[^\"\\r\\n]*\"|[^\\s\"]+))\\s+){0,16}(?:-c\\s*(?<body>[\\s\\S]+)|(?:--\\s+)?(?<file>\"[^\"\\r\\n]+\"|[^\"\\s-][^\"\\s]*)(?=\\s|$))");
		hashtable.Add("ScriptPrelude", "ctypes");
		hashtable.Add("ScriptRuntime", "(?i)(?:^|[\\\\/])(?:pythonw?(?:\\d+(?:\\.\\d+)?)?|pyw?)\\.exe$");
		hashtable.Add("ScriptSignals", new string[5]
		{
			"(?im)^[ \\t]*(?:from\\s+ctypes\\b|import\\s+[^\\r\\n;#]{0,192}\\bctypes\\b)",
			"(?i)\\b(?:WriteProcessMemory|NtWriteVirtualMemory|ZwWriteVirtualMemory)\\b",
			"(?i)\\b(?:CreateRemoteThread(?:Ex)?|NtCreateThreadEx|RtlCreateUserThread)\\b",
			"(?i)\\b(?:VirtualAllocEx|NtAllocateVirtualMemory|ZwAllocateVirtualMemory)\\b",
			"(?i)\\b(?:urlopen|urlretrieve|requests\\s*\\.\\s*(?:get|request)|httpx\\s*\\.\\s*get|unpack_from|pack_into|pefile)\\b"
		});
		hashtable.Add("Services", new string[4]
		{
			"EventLog",
			"SysMain",
			"DPS",
			"PcaSvc"
		});
		hashtable.Add("ShortExe", "^(?:delta|д[еэ]льта)(?:[ ._-]*v?\\d+(?:[._-]\\d+)*)?(?:[ ._-]+(?:x64|x86|win64|win32))?(?:\\s*\\(\\d{1,4}\\))*\\.exe(?:\\.disabled)?$");
		hashtable.Add("ShortId", "delta");
		hashtable.Add("SmallLength", int.Parse("30720", CultureInfo.InvariantCulture));
		hashtable.Add("SmallMessage", "Vec.dll pattern: exact size of 30720 bytes and the AxisAlignedBB string.");
		hashtable.Add("WideMarker", "Horizon startup failed; read LoaderMapperGetStatus for the error code.\u0000");
		hashtable.Add("WindowHours", int.Parse("1", CultureInfo.InvariantCulture));
		ResourceIntegrity.Method_4_A(hashtable, "179a1cf1373e669b129961facabdba5ded432f2efca502c2be9f55acac89ab56");
		return hashtable;
	}
}

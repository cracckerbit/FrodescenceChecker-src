<div align="center">

![Frodescence Checker — recovered source](assets/readme-banner.svg)

**Восстановленные исходники чекера Minecraft-клиентов и следов их запуска**

![C# 12](https://img.shields.io/badge/C%23-12-9276db?style=flat-square)
![.NET Framework 4.8](https://img.shields.io/badge/.NET_Framework-4.8-647ce0?style=flat-square)
![PowerShell 5.1](https://img.shields.io/badge/PowerShell-5.1-477ec2?style=flat-square)
![Platform Windows](https://img.shields.io/badge/platform-Windows-55738c?style=flat-square)
![Recovered version 0.4.21](https://img.shields.io/badge/recovered-0.4.21-39aa86?style=flat-square)

[Возможности](#возможности) · [Что ищет](#что-ищет) · [Сборка](#сборка) · [Исходники](#навигация-по-исходникам) · [Анализ](analysis/STATIC-REPORT.md)

</div>

## О проекте

Frodescence Checker — Windows-приложение с интерфейсом на C# и сканером на PowerShell. Оно проверяет файлы Minecraft-клиентов, содержимое модов и доступные журналы Windows, помогая собрать материал для ручной проверки.

В этом репозитории опубликована реконструкция версии **0.4.21**, полученная статическим разбором `FrodescenceChecker.exe`. Раскрыты **502 строковые константы**, восстановлены C#-модули и сохранены четыре оригинальных встроенных ресурса.

> **Статус восстановления:** EXE успешно скомпилирован локально — 0 ошибок, 29 предупреждений. Оригинал, вложенные программы и восстановленная сборка не запускались. Работоспособность на Windows пока не проверена.

## Возможности

| Направление | Что проверяет |
| :--- | :--- |
| **Файлы** | Названия, пути, SHA256, размеры, PE-заголовки и сведения о продукте |
| **Моды и архивы** | Fabric, Quilt, Forge, NeoForge, ID модов, классы и точки входа JAR |
| **История Windows** | Доступные события Sysmon, Prefetch, PCA и USN Journal |
| **Поиск и корреляция** | Индекс Everything, Java launcher logs, связи между запуском и удалением |
| **Дополнительная проверка** | Вызов `jmd.exe` с проверкой его контрольной суммы |

Для результатов предусмотрены разные уровни уверенности, а для источников — отметки о неполноте или недоступности. Подробный разбор: [как устроен поиск и где его ограничения](analysis/DETECTION.md).

## Что ищет

<details>
<summary><strong>Клиенты, загрузчики, прокси и моды из встроенных правил</strong></summary>

| Группа | Названия |
| :--- | :--- |
| Клиенты и загрузчики | Nursultan / Nurik, Dimasik, WexSide, Expensive, Haruka, Venus Client, Impact Client, Delta, Zenith / Zenit, Doomsday, SamPois, Mhub, SystemDLC, Aurora DLC, Velka Launcher |
| Прокси | Takker, Xameleon, Faker, Mioxy |
| Моды и кандидаты | LiquidBounce, Wurst, Extended Hitbox, CatLean, NexonClient, AutoAttack, AutoBuy, Baritone |
| Отдельные маркеры | Horizon loader, Loader Mapper.dll, Vec.dll |

В базе есть **19 эталонных образцов**. Для остальных правил используются имена, метаданные и признаки содержимого. Наличие названия в списке не гарантирует обнаружение всех версий; совпадение само по себе не доказывает использование чита.

Полная база: [`DetectionRules.cs`](src/A/DetectionRules.cs).

</details>

## Сборка

**Для сборки:** Windows, Git и .NET SDK 8. **Для работы приложения:** .NET Framework 4.8 и Windows PowerShell 5.1.

```powershell
git clone https://github.com/cracckerbit/FrodescenceChecker-src.git
cd FrodescenceChecker-src
.\build.ps1
```

Результат — `dist/FrodescenceChecker.exe`. Скрипт выполняет восстановление зависимостей, компиляцию и вывод SHA256; приложение не запускает.

<details>
<summary>Ручная сборка и шаблон GitHub Actions</summary>

```powershell
dotnet restore FrodescenceChecker.csproj
dotnet build FrodescenceChecker.csproj -c Release -o dist
```

В [`ci/build.yml.example`](ci/build.yml.example) находится шаблон сборки на Windows с сохранением результата в Artifacts. Для включения скопируйте его в `.github/workflows/build.yml` через GitHub или с токеном, имеющим право `workflow`. Шаблон пока не проверялся в GitHub; статус успешной CI-сборки не заявляется.

Reference assemblies PowerShell используются только при компиляции. Они не должны подменять установленный Windows PowerShell.

</details>

## Навигация по исходникам

| Файл / каталог | Назначение |
| :--- | :--- |
| [`src/A/MainForm.cs`](src/A/MainForm.cs) | Интерфейс и управление проверкой |
| [`src/A/PowerShellScanner.cs`](src/A/PowerShellScanner.cs) | Загрузка детектора и работа с PowerShell runspace |
| [`src/A/DetectionRules.cs`](src/A/DetectionRules.cs) | Названия, сигнатуры, эталоны и параметры поиска |
| [`src/LocalJournal.cs`](src/LocalJournal.cs) | Работа с USN и локальными артефактами Windows |
| [`src/EverythingIndex.cs`](src/EverythingIndex.cs) | Получение индекса через IPC Everything |
| [`src/A/ToolkitExtractor.cs`](src/A/ToolkitExtractor.cs) | Распаковка встроенных утилит |
| [`resources/detector.source.ps1`](resources/detector.source.ps1) | Распакованный текст основного детектора |
| [`analysis/`](analysis/) | Статический отчёт, хеши, инвентаризация и результаты сборки |

## Точность восстановления

Встроенные ресурсы новой сборки побайтно совпадают с оригинальными. Проверить их хеши можно отдельно:

```sh
python tools/verify_resources.py
```

Имена обфусцированных символов восстановлены условно. Новая сборка **не совпадает с исходным EXE побайтово**: изменены имена и метаданные, а код скомпилирован заново. Эквивалентность поведения не подтверждена запуском.

`resources/detector.ps1` содержит оригинальный **GZip-ресурс**. Файл `detector.source.ps1` предназначен для чтения: его редактирование не изменит встроенный сканер. Для изменения детектора потребуется обновить сжатый ресурс и его ожидаемый хеш в [`ResourceIntegrity.cs`](src/A/ResourceIntegrity.cs).

## Результаты статической проверки

В восстановленном коде самого чекера не обнаружены явные механизмы отправки данных, кражи паролей, закрепления в системе или отключения антивируса. Полное антивирусное заключение по комплекту не получено: сторонние программы из `toolkits.zip` прошли предварительную статическую инвентаризацию, без запуска и полного анализа поведения.

- [Статический отчёт](analysis/STATIC-REPORT.md)
- [Методы поиска и оценка надёжности](analysis/DETECTION.md)
- [Инвентаризация вложений и SHA256](analysis/toolkit_inventory.json)
- [Результат локальной компиляции](analysis/build-result.json)

Сторонние программы и изображения перенесены из исходного EXE. Их авторство и лицензии этим восстановлением не меняются.

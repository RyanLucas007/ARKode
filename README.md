<div align="center">

# ARKode

A lightweight desktop tool for generating organized ARK mod spawn codes.

<p>
  <a href="./README.pt-BR.md">🇧🇷 Português</a> |
  🇺🇸 English
</p>

</div>

---

## 🖼️ Preview

> Recommended screenshots:
>
> - Main application window
> - Excel export preview
> - Generated TXT/Excel files inside a mod folder

```md
<img width="1066" height="753" alt="image" src="https://github.com/user-attachments/assets/c7a07bf3-8fac-44e9-8da0-4ae5c0b86a35" />

<img width="1914" height="805" alt="image" src="https://github.com/user-attachments/assets/e93571af-f303-491b-8e86-84c3c6366c3e" />

<img width="259" height="57" alt="image" src="https://github.com/user-attachments/assets/8552caef-b9c9-451d-a74e-3441da713556" />

```

---

## 🧠 What is this project?

**ARKode** is a Windows desktop tool created to help ARK modders generate spawn code documentation more easily.

The application scans the root folder of an ARK mod, detects supported `.uasset` files, and generates organized spawn codes for items, engrams, wild creatures, and tamed creatures.

It was created to simplify a repetitive task in ARK modding workflows: manually writing and organizing spawn commands for testing, documentation, Steam Workshop pages, Discord servers, or internal mod development.

---

## 📌 About the project

**ARKode** is focused on generating clean and organized spawn code files for mods from:

- **ARK: Survival Evolved**
- **ARK: Survival Ascended**

The project contains a simple Windows Forms interface where the user can select a mod folder, scan assets, preview detected classes, and export the result as `.txt` and `.xlsx`.

The main idea is to provide a practical tool for modders who need a fast way to document their mod assets without manually writing every spawn command.

---

## 🎯 Project goal

The goal of this project is to:

- Make ARK mod spawn code generation easier;
- Support both ARK: Survival Evolved and ARK: Survival Ascended folder structures;
- Generate organized documentation for items, engrams, and creatures;
- Export professional Excel files for better readability;
- Reduce manual work during mod testing and documentation;
- Create a simple, lightweight, and easy-to-use desktop utility;
- Serve as a useful open source tool for ARK modding workflows.

---

## 🧩 Main features

- Select the root folder of an ARK mod;
- Automatically detect the mod name;
- Detect ARK: Survival Evolved and ARK: Survival Ascended folder structures;
- Scan `.uasset` files recursively;
- Detect supported asset types based on naming patterns;
- Generate spawn codes for:
  - Engrams;
  - Items;
  - Wild creatures;
  - Tamed creatures using `GMSummon`;
- Export results as `.txt`;
- Export results as a formatted `.xlsx` spreadsheet;
- Generate separated Excel sheets for:
  - Items;
  - Engrams;
  - Dinos Wild;
  - Dinos Tamed;
- Optional filter to exclude assets containing `Base` in the class name;
- Simple fixed-size desktop interface;
- Custom application icon.

---

## 🧬 Supported asset patterns

ARKode currently detects assets using common ARK modding naming conventions.

| Asset Type | Detection Pattern |
|---|---|
| Engrams | Files starting with `EngramEntry` |
| Items | Files starting with `PrimalItem` |
| Creatures | Files containing `Character_BP` |

---

## 📁 Supported mod folder structures

### ARK: Survival Evolved

Example:

```txt
F:\ARKEditor\Projects\ShooterGame\Content\Mods\MyMod
```

### ARK: Survival Ascended

Example:

```txt
F:\ARKDevkit\Projects\ShooterGame\Mods\MyMod
```

ARKode builds Blueprint paths using this format:

```txt
/Game/Mods/ModName/Folder/AssetName.AssetName
```

---

## 🧾 Example generated codes

### Item spawn code

```txt
admincheat GiveItem "Blueprint'/Game/Mods/MyMod/Items/PrimalItem_Example.PrimalItem_Example'" 1 1 0
```

### Wild creature spawn code

```txt
admincheat SpawnDino "Blueprint'/Game/Mods/MyMod/Dinos/Rex/Rex_Character_BP.Rex_Character_BP'" 500 0 0 120
```

### Tamed creature spawn code

```txt
admincheat GMSummon "Rex_Character_BP_C" 120
```

---

## 🖼️ Screenshot placement guide

To keep the repository organized, screenshots should be placed inside:

```txt
docs/screenshots/
```

Recommended files:

```txt
docs/screenshots/app-preview.png
docs/screenshots/excel-preview.png
docs/screenshots/generated-files-preview.png
```

Suggested screenshot sections:

### Application preview

Place a screenshot showing the main ARKode interface after scanning a mod folder.

```md
![ARKode App Preview](./docs/screenshots/app-preview.png)
```

### Excel export preview

Place a screenshot showing the generated `.xlsx` file with formatted sheets, filters, colors, and organized columns.

```md
![Excel Export Preview](./docs/screenshots/excel-preview.png)
```

### Generated files preview

Place a screenshot showing the generated `.txt` and `.xlsx` files inside the selected mod folder.

```md
![Generated Files Preview](./docs/screenshots/generated-files-preview.png)
```

---

## ⚙️ Technologies and tools used

- C#
- Windows Forms
- .NET
- ClosedXML
- Visual Studio
- Git / GitHub

---

## 💻 How to download, open, or run this project

To open or run this project from source, follow the steps below.

### Step by step

1. Clone this repository:

```bash
git clone https://github.com/your-username/ARKode.git
```

2. Open the project folder:

```bash
cd ARKode
```

3. Open the solution file in Visual Studio:

```txt
ARKode.slnx
```

4. Restore NuGet packages if Visual Studio does not restore them automatically.

5. Build the solution.

6. Run the project from Visual Studio.

---

## ▶️ How to use ARKode

1. Open ARKode.
2. Click **Select Folder**.
3. Select the root folder of your ARK mod.
4. Click **Scan**.
5. Review the detected assets in the preview table.
6. Choose the desired export formats:
   - TXT
   - Excel `.xlsx`
7. Optionally enable or disable the filter:
   - **Exclude assets with "Base" in name**
8. Click **Generate Files**.

The generated files will be saved inside the selected mod folder.

---

## 📤 Exported files

ARKode can generate:

```txt
ModName_SpawnCodes.txt
ModName_SpawnCodes.xlsx
```

The Excel file contains separated sheets for better organization:

```txt
Items
Engrams
Dinos Wild
Dinos Tamed
```

---

## 📁 Basic structure

```txt
ARKode/
├── Assets/
│   └── ARKode.ico
│
├── Core/
│   ├── ArkModDetector.cs
│   ├── ArkModInfo.cs
│   ├── BlueprintPathBuilder.cs
│   └── SpawnCodeScanner.cs
│
├── Exporters/
│   ├── ExcelExporter.cs
│   └── TxtExporter.cs
│
├── Models/
│   ├── ArkGameType.cs
│   ├── SpawnAssetType.cs
│   └── SpawnEntry.cs
│
├── Properties/
├── docs/
│   └── screenshots/
│
├── MainForm.cs
├── MainForm.Designer.cs
├── MainForm.resx
├── Program.cs
├── ARKode.csproj
├── ARKode.slnx
├── README.md
└── README.en.md
```

---

## 🚧 Project status

Current status:

- [ ] Initial idea
- [ ] In development
- [x] Functional
- [x] In testing
- [ ] Finished
- [ ] Archived

---

## 📚 What I learned from this project

- How to create a Windows Forms desktop application;
- How to organize a C# project using separate folders and classes;
- How to scan directories and filter files recursively;
- How to generate ARK spawn codes from file paths and class names;
- How to support different ARK DevKit folder structures;
- How to export formatted Excel files using ClosedXML;
- How to prepare a small desktop tool for GitHub and public use.

---

## 📝 Personal notes

This project was created as a practical tool for ARK modding workflows.

The main motivation was to improve an old spawn code generation idea and turn it into a more organized, modern, and useful desktop application.

Some parts may change over time as new features are added or as the ARK modding workflow evolves.

If I return to this repository after a long time, I should start by checking:

1. `MainForm.cs` — main application interface;
2. `Core/SpawnCodeScanner.cs` — asset scanning and spawn code logic;
3. `Core/BlueprintPathBuilder.cs` — Blueprint path generation;
4. `Exporters/ExcelExporter.cs` — Excel export formatting;
5. `Models/SpawnEntry.cs` — main data structure used by the app.

---

## 🗺️ Roadmap

Possible future improvements:

- Add custom output folder selection;
- Add custom spawn distance settings;
- Add language selection;
- Add dark mode;
- Add configurable Excel colors;
- Add advanced filters by folder, class, or asset type;
- Add export presets;
- Add automatic GitHub release builds;
- Add support for more ARK naming patterns;
- Add a settings file to save user preferences.

---

## ⚠️ Important notes

ARKode does not read internal Blueprint data from `.uasset` files.

It works by scanning file names and folder paths, then generating commands based on common ARK modding naming conventions.

Because of that, generated commands should always be tested in-game or inside your modding workflow.

---

## ⚖️ Disclaimer

ARKode is an independent fan-made utility created for ARK modding workflows.

This project is not affiliated with, endorsed by, sponsored by, or officially connected to Studio Wildcard, Snail Games, Unreal Engine, or any official ARK product.

All ARK-related names, trademarks, assets, and references belong to their respective owners.

---

## 📄 License

This project is released under the MIT License.

See the `LICENSE` file for more information.

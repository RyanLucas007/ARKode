<div align="center">

# ARKode
<!--
<p>
  🇺🇸 English |
  <a href="./README.pt-BR.md">🇧🇷 Portuguese</a>
</p> -->

</div>

---

## 🖼️ Preview

### Interface

<img width="1066" height="753" alt="ARKode interface preview" src="https://github.com/user-attachments/assets/c7a07bf3-8fac-44e9-8da0-4ae5c0b86a35" />

---

## 🧠 What is this project?

**ARKode** is a desktop tool used to generate spawn codes for **ARK: Survival Evolved** and **ARK: Survival Ascended**.

It was created to help modders get the spawn codes from their mods without having to write everything manually.

---

## 📌 About the project

**ARKode** is focused on generating organized spawn code files for mods from:

- **ARK: Survival Evolved**
- **ARK: Survival Ascended**

The project contains a simple and intuitive interface where the user can select the folder where their mod is located. ARKode then scans the assets and exports `.txt` and/or `.xlsx` files.

The main idea is to provide a practical tool for documenting spawn codes without having to write them manually.

---

## 🎯 Project goal

The goal of this project is to:

- Make ARK mod spawn code generation easier;
- Support both ARK: Survival Evolved and ARK: Survival Ascended folder structures;
- Generate organized documentation for items, engrams, and creatures;
- Export professional Excel files for better readability;
- Reduce manual work during mod testing and documentation;
- Create a simple, lightweight, and easy-to-use desktop tool;
- Serve as a useful open source tool for ARK modding workflows.

---

## 🧩 Main features

- Select the root folder of an ARK mod;
- Automatically detect the mod name;
- Detect ARK: Survival Evolved and ARK: Survival Ascended folder structures;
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
- Optional filter to exclude assets containing `Base` in the class name.

---

## 🧬 Supported asset patterns

ARKode currently detects assets using common ARK modding naming conventions.

| Asset Type | Detection Pattern |
|---|---|
| Engrams | Files starting with `EngramEntry` |
| Items | Files starting with `PrimalItem` |
| Creatures | Files containing `Character_BP` |

---

### Excel export preview

<img width="1914" height="805" alt="ARKode Excel export preview" src="https://github.com/user-attachments/assets/e93571af-f303-491b-8e86-84c3c6366c3e" />

### Interface preview after scanning a mod

<img width="1062" height="749" alt="ARKode scanned interface preview" src="https://github.com/user-attachments/assets/3a4ecd31-12d4-4e87-83bb-3d9fcf6822ef" />

---

## ⚙️ Technologies and tools used

- C#
- Windows Forms
- .NET
- ClosedXML
- Visual Studio 2026
- Git / GitHub

---

## 💻 How to run this project

### Executable

1. If you only want to use the application, you can download the executable without downloading the source code.

### Source code

#### Step by step

1. Clone or download this repository.

2. Open the project folder:

```bash
cd ARKode
```

3. Open the solution file in Visual Studio:

```txt
ARKode.slnx
```

4. Restore the NuGet packages if Visual Studio does not restore them automatically.

5. Build the solution.

6. Run the project through Visual Studio.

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

## 📁 Project structure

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
└── README.pt-BR.md
```

---

## 📝 Personal notes

This project was created as a practical tool for ARK modding workflows.

The main motivation was to improve an old spawn code generation idea and turn it into a more organized, modern, and useful desktop application.

Some parts may change over time as new features are added or as the ARK modding workflow evolves.

If I return to this repository after a long time, I should start by checking:

1. `MainForm.cs` — main application interface;
2. `Core/SpawnCodeScanner.cs` — asset scanning and spawn code generation logic;
3. `Core/BlueprintPathBuilder.cs` — Blueprint path generation;
4. `Exporters/ExcelExporter.cs` — Excel export formatting;
5. `Models/SpawnEntry.cs` — main data structure used by the app.

---

## 🗺️ Roadmap

Possible future improvements:

- Add custom output folder selection;
- Add language selection;
- Add dark mode;
- Add configurable Excel colors;
- Add advanced filters by folder, class, or asset type;
- Add export presets;
- Add automatic builds for GitHub Releases;
- Add a settings file to save user preferences.

---

## ⚖️ Disclaimer

ARKode is an independent tool created for ARK modding workflows.

This tool was inspired by the open source **Ark Spawn Code Generator** created by Anthonys (Dr_Pennysworth#3412): https://github.com/DrPennysworth/ArkSpawnCodeGen

This project is not affiliated with, endorsed by, sponsored by, or officially connected to Studio Wildcard, Snail Games, Unreal Engine, or any official ARK product.

All ARK-related names, trademarks, assets, and references belong to their respective owners.

---

## 📄 License

This is a work based on files by Anthonys (Dr_Pennysworth#3412): https://github.com/DrPennysworth/ArkSpawnCodeGen. All credits are due to him.

See the `LICENSE` file for more information.

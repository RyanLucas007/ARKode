<div align="center">

# ARKode

<p>
  <a href="./README.md">🇺🇸 English</a> |
  🇧🇷 Português
</p>

</div>

---

## 🖼️ Preview

### Interface

<img width="1066" height="753" alt="ARKode interface preview" src="https://github.com/user-attachments/assets/c7a07bf3-8fac-44e9-8da0-4ae5c0b86a35" />

---

## 🧠 O que é este projeto?

**ARKode** é uma ferramenta desktop utilizada para gerar spawn codes dos jogos Ark Survival Evolved e Ark Survival Ascended.

Ela foi criada para facilitar os modders de obter o spawn code de seu mod sem a necessidade de fazer tudo manualmente.

---

## 📌 Sobre o projeto

**ARKode** é focado em gerar arquivos de spawn codes organizados para mods de:

- **ARK: Survival Evolved**
- **ARK: Survival Ascended**

O projeto contém uma interface simples e intuitiva aonde o usuário pode selecionar a pasta que está localizado seu mod e então ele vai escanear os assets e depois exportar arquivos `.txt` e/ou `.xlsx`

A principal ideia é oferecer uma ferramenta prática e para documentar os spawn code sem ter que escrever de forma manualmente.

---

## 🎯 Objetivo do projeto

O objetivo deste projeto é:

- Facilitar a geração de spawn codes para mods de ARK;
- Suportar as estruturas de pasta de ARK: Survival Evolved e ARK: Survival Ascended;
- Gerar documentação organizada para itens, engrams e criaturas;
- Exportar arquivos Excel profissionais para melhor leitura;
- Reduzir trabalho manual durante testes e documentação de mods;
- Criar uma ferramenta desktop simples, leve e fácil de usar;
- Servir como uma ferramenta open source útil para fluxos de modding de ARK.

---

## 🧩 Funcionalidades principais

- Selecionar a pasta raiz de um mod de ARK;
- Detectar automaticamente o nome do mod;
- Detectar estruturas de pasta de ARK: Survival Evolved e ARK: Survival Ascended;
- Gerar spawn codes para:
  - Engrams;
  - Itens;
  - Criaturas selvagens;
  - Criaturas domadas usando `GMSummon`;
- Exportar resultados como `.txt`;
- Exportar resultados como uma planilha `.xlsx` formatada;
- Gerar abas separadas no Excel para:
  - Items;
  - Engrams;
  - Dinos Wild;
  - Dinos Tamed;
- Filtro opcional para excluir assets que contenham `Base` no nome da classe;

---

## 🧬 Padrões de assets suportados

Atualmente, o ARKode detecta assets usando convenções comuns de nomes em mods de ARK.

| Tipo de Asset | Padrão de Detecção |
|---|---|
| Engrams | Arquivos que começam com `EngramEntry` |
| Itens | Arquivos que começam com `PrimalItem` |
| Criaturas | Arquivos que contêm `Character_BP` |

---

### Preview da exportação em Excel

<img width="1914" height="805" alt="ARKode Excel export preview" src="https://github.com/user-attachments/assets/e93571af-f303-491b-8e86-84c3c6366c3e" />

### Preview da interface após escanear um mod
<img width="1062" height="749" alt="image" src="https://github.com/user-attachments/assets/3a4ecd31-12d4-4e87-83bb-3d9fcf6822ef" />

---

## ⚙️ Tecnologias e ferramentas usadas

- C#
- Windows Forms
- .NET
- ClosedXML
- Visual Studio 2026
- Git / GitHub

---

## 💻 Como executar este projeto

Executável

1. Se quiser utilizar somente o executável você pode baixa-lo sozinho sem a source.

Source Code

### Passo a passo

1. Clone/Baixe o repositório atual

2. Acesse a pasta do projeto:

```bash
cd ARKode
```

3. Abra o arquivo da solução no Visual Studio:

```txt
ARKode.slnx
```

4. Restaure os pacotes NuGet caso o Visual Studio não restaure automaticamente.

5. Faça o build da solução.

6. Execute o projeto pelo Visual Studio.

---

## ▶️ Como usar o ARKode

1. Abra o ARKode.
2. Clique em **Select Folder**.
3. Selecione a pasta raiz do seu mod de ARK.
4. Clique em **Scan**.
5. Revise os assets detectados na tabela de prévia.
6. Escolha os formatos de exportação desejados:
   - TXT
   - Excel `.xlsx`
7. Opcionalmente, habilite ou desabilite o filtro:
   - **Exclude assets with "Base" in name**
8. Clique em **Generate Files**.

Os arquivos gerados serão salvos dentro da pasta do mod selecionado.

---

## 📤 Arquivos exportados

O ARKode pode gerar:

```txt
ModName_SpawnCodes.txt
ModName_SpawnCodes.xlsx
```

O arquivo Excel contém abas separadas para melhor organização:

```txt
Items
Engrams
Dinos Wild
Dinos Tamed
```

---

## 📁 Estrutura do projeto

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

## 📝 Observações pessoais

Este projeto foi criado como uma ferramenta prática para fluxos de modding de ARK.

A principal motivação foi melhorar uma ideia antiga de geração de spawn codes e transformá-la em uma aplicação desktop mais organizada, moderna e útil.

Algumas partes podem mudar com o tempo conforme novos recursos forem adicionados ou conforme o fluxo de modding de ARK evoluir.

Caso eu volte neste repositório depois de muito tempo, devo começar olhando por:

1. `MainForm.cs` — interface principal da aplicação;
2. `Core/SpawnCodeScanner.cs` — lógica de escaneamento de assets e geração de spawn codes;
3. `Core/BlueprintPathBuilder.cs` — geração de Blueprint paths;
4. `Exporters/ExcelExporter.cs` — formatação da exportação em Excel;
5. `Models/SpawnEntry.cs` — estrutura principal de dados usada pelo app.

---

## 🗺️ Roadmap

Possíveis melhorias futuras:

- Adicionar seleção personalizada de pasta de saída;
- Adicionar seleção de idioma;
- Adicionar modo escuro;
- Adicionar cores configuráveis para o Excel;
- Adicionar filtros avançados por pasta, classe ou tipo de asset;
- Adicionar presets de exportação;
- Adicionar builds automáticas para GitHub Releases;
- Adicionar um arquivo de configurações para salvar preferências do usuário.

---

## ⚖️ Aviso legal

ARKode é uma ferramente independente criada para fluxos de modding para o ARK.

Esta foi uma ferramenta inspirada no Ark Spawn Code Generator de Anthonys(Dr_Pennysworth#3412) em open source --> https://github.com/DrPennysworth/ArkSpawnCodeGen

Este projeto não é afiliado, endossado, patrocinado ou oficialmente conectado à Studio Wildcard, Snail Games, Unreal Engine ou qualquer produto oficial de ARK.

Todos os nomes, marcas, assets e referências relacionados a ARK pertencem aos seus respectivos proprietários.

---

## 📄 Licença

Este é um trabalho baseado no Anthonys(Dr_Pennysworth#3412) files. https://github.com/DrPennysworth/ArkSpawnCodeGen, devo todos os créditos a ele.

Veja o arquivo `LICENSE` para mais informações.

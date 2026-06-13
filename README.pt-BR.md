<div align="center">

# ARKode

Uma ferramenta desktop leve para gerar spawn codes organizados para mods de ARK.

<p>
  <a href="./README.md">🇺🇸 English</a> |
  🇧🇷 Português
</p>

</div>

---

## 🖼️ Preview

### Interface

<img width="1066" height="753" alt="ARKode interface preview" src="https://github.com/user-attachments/assets/c7a07bf3-8fac-44e9-8da0-4ae5c0b86a35" />

### Excel exportado

<img width="1914" height="805" alt="ARKode Excel export preview" src="https://github.com/user-attachments/assets/e93571af-f303-491b-8e86-84c3c6366c3e" />

### TXT exportado

<img width="1918" height="964" alt="ARKode TXT export preview" src="https://github.com/user-attachments/assets/b87f9e7b-0156-48bf-8f2f-b304756890b1" />

---

## 🧠 O que é este projeto?

**ARKode** é uma ferramenta desktop para Windows criada para ajudar modders de ARK a gerar documentação de spawn codes com mais facilidade.

A aplicação escaneia a pasta raiz de um mod de ARK, detecta arquivos `.uasset` suportados e gera spawn codes organizados para itens, engrams, criaturas selvagens e criaturas domadas.

Ela foi criada para simplificar uma tarefa repetitiva no fluxo de desenvolvimento de mods para ARK: escrever e organizar manualmente comandos de spawn para testes, documentação, páginas da Steam Workshop, servidores do Discord ou desenvolvimento interno de mods.

---

## 📌 Sobre o projeto

**ARKode** é focado em gerar arquivos de spawn codes limpos e organizados para mods de:

- **ARK: Survival Evolved**
- **ARK: Survival Ascended**

O projeto contém uma interface simples em Windows Forms onde o usuário pode selecionar a pasta de um mod, escanear os assets, visualizar as classes detectadas e exportar o resultado como `.txt` e `.xlsx`.

A ideia principal é oferecer uma ferramenta prática para modders que precisam de uma forma rápida de documentar os assets do mod sem escrever cada comando de spawn manualmente.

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
- Escanear arquivos `.uasset` recursivamente;
- Detectar tipos de assets suportados com base em padrões de nome;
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
- Interface desktop simples com tamanho fixo;
- Ícone personalizado da aplicação.

---

## 🧬 Padrões de assets suportados

Atualmente, o ARKode detecta assets usando convenções comuns de nomes em mods de ARK.

| Tipo de Asset | Padrão de Detecção |
|---|---|
| Engrams | Arquivos que começam com `EngramEntry` |
| Itens | Arquivos que começam com `PrimalItem` |
| Criaturas | Arquivos que contêm `Character_BP` |

---

## 📁 Estruturas de pasta suportadas

### ARK: Survival Evolved

Exemplo:

```txt
F:\ARKEditor\Projects\ShooterGame\Content\Mods\MyMod
```

### ARK: Survival Ascended

Exemplo:

```txt
F:\ARKDevkit\Projects\ShooterGame\Mods\MyMod
```

O ARKode constrói os Blueprint paths usando este formato:

```txt
/Game/Mods/ModName/Folder/AssetName.AssetName
```

---

## 🧾 Exemplos de códigos gerados

### Código de spawn de item

```txt
admincheat GiveItem "Blueprint'/Game/Mods/MyMod/Items/PrimalItem_Example.PrimalItem_Example'" 1 1 0
```

### Código de spawn de criatura selvagem

```txt
admincheat SpawnDino "Blueprint'/Game/Mods/MyMod/Dinos/Rex/Rex_Character_BP.Rex_Character_BP'" 500 0 0 120
```

### Código de spawn de criatura domada

```txt
admincheat GMSummon "Rex_Character_BP_C" 120
```

---

## 🖼️ Guia de organização das imagens

Para manter o repositório organizado, as screenshots podem ser colocadas dentro de:

```txt
docs/screenshots/
```

Arquivos recomendados:

```txt
docs/screenshots/app-preview.png
docs/screenshots/excel-preview.png
docs/screenshots/generated-files-preview.png
```

Se preferir usar imagens enviadas diretamente pelo GitHub, também é possível manter os links `user-attachments`, como foi feito na seção de preview deste README.

Seções sugeridas para screenshots:

### Preview da aplicação

Adicione uma screenshot mostrando a interface principal do ARKode depois de escanear a pasta de um mod.

```md
![ARKode App Preview](./docs/screenshots/app-preview.png)
```

### Preview da exportação em Excel

Adicione uma screenshot mostrando o arquivo `.xlsx` gerado com abas formatadas, filtros, cores e colunas organizadas.

```md
![Excel Export Preview](./docs/screenshots/excel-preview.png)
```

### Preview dos arquivos gerados

Adicione uma screenshot mostrando os arquivos `.txt` e `.xlsx` gerados dentro da pasta do mod selecionado.

```md
![Generated Files Preview](./docs/screenshots/generated-files-preview.png)
```

---

## ⚙️ Tecnologias e ferramentas usadas

- C#
- Windows Forms
- .NET
- ClosedXML
- Visual Studio
- Git / GitHub

---

## 💻 Como baixar, abrir ou executar este projeto

Para abrir ou executar este projeto a partir do código-fonte, siga os passos abaixo.

### Passo a passo

1. Clone este repositório:

```bash
git clone https://github.com/your-username/ARKode.git
```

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

## 📁 Estrutura básica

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

## 🚧 Status do projeto

Status atual:

- [ ] Ideia inicial
- [ ] Em desenvolvimento
- [x] Funcional
- [x] Em testes
- [ ] Finalizado
- [ ] Arquivado

---

## 📚 O que aprendi com este projeto

- Como criar uma aplicação desktop com Windows Forms;
- Como organizar um projeto C# usando pastas e classes separadas;
- Como escanear diretórios e filtrar arquivos recursivamente;
- Como gerar spawn codes de ARK usando caminhos de arquivos e nomes de classes;
- Como suportar diferentes estruturas de pasta do ARK DevKit;
- Como exportar arquivos Excel formatados usando ClosedXML;
- Como preparar uma pequena ferramenta desktop para GitHub e uso público.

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
- Adicionar configurações personalizadas de distância de spawn;
- Adicionar seleção de idioma;
- Adicionar modo escuro;
- Adicionar cores configuráveis para o Excel;
- Adicionar filtros avançados por pasta, classe ou tipo de asset;
- Adicionar presets de exportação;
- Adicionar builds automáticas para GitHub Releases;
- Adicionar suporte para mais padrões de nomes usados em ARK;
- Adicionar um arquivo de configurações para salvar preferências do usuário.

---

## ⚠️ Observações importantes

O ARKode não lê os dados internos dos Blueprints dentro dos arquivos `.uasset`.

Ele funciona escaneando nomes de arquivos e caminhos de pastas, depois gera comandos com base em convenções comuns de nomes usadas em mods de ARK.

Por causa disso, os comandos gerados devem sempre ser testados dentro do jogo ou dentro do seu fluxo de modding.

---

## ⚖️ Aviso legal

ARKode é uma ferramenta independente criada por fã para fluxos de modding de ARK.

Este projeto não é afiliado, endossado, patrocinado ou oficialmente conectado à Studio Wildcard, Snail Games, Unreal Engine ou qualquer produto oficial de ARK.

Todos os nomes, marcas, assets e referências relacionados a ARK pertencem aos seus respectivos proprietários.

---

## 📄 Licença

Este projeto é lançado sob a licença MIT.

Veja o arquivo `LICENSE` para mais informações.

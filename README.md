<div align="center">

# DIO Bootcamps & Desafios — WallCod

Repositório centralizado com projetos, desafios práticos e laboratórios desenvolvidos nos bootcamps e formações da [Digital Innovation One (DIO)](https://www.dio.me/), organizados por trilha/bootcamp.

![C#](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![DIO](https://img.shields.io/badge/DIO-Bootcamps-FF4B4B?style=for-the-badge)

</div>

## Sobre

Monorepo criado para manter o portfólio GitHub limpo e navegável, concentrando cada bootcamp ou formação da DIO em sua própria pasta, com projetos isolados, testes automatizados e documentação individual.

## Bootcamps e Trilhas

| Bootcamp / Formação | Stack Principal | Desafios | Pasta |
| :--- | :--- | :--- | :--- |
| 🚀 WEX — Desenvolvimento .NET e QA | C# 12 · .NET 8.0 · xUnit | 1 ativo neste hub | [`wex-desenvolvimento-dotnet-qa/`](./wex-desenvolvimento-dotnet-qa/) |

## Catálogo de Desafios

| Bootcamp | Desafio | Descrição | Código |
| :--- | :--- | :--- | :--- |
| WEX (.NET & QA) | Abstraindo um Celular com POO | Modelagem orientada a objetos com classe abstrata `Smartphone`, herança (`Nokia`, `Iphone`), polimorfismo e testes xUnit. | [`trilha-net-poo-desafio`](./wex-desenvolvimento-dotnet-qa/trilha-net-poo-desafio/) |

## Arquitetura do Repositório

```text
DIO-Bootcamps/
├── wex-desenvolvimento-dotnet-qa/
│   ├── trilha-net-poo-desafio/       # Sistema de Smartphones com POO em C#/.NET 8
│   └── README.md                     # Índice do bootcamp WEX
├── .gitignore
└── README.md
```

## Como rodar um projeto

1. Clone o repositório:
   ```bash
   git clone https://github.com/WallCod/DIO-Bootcamps.git
   cd DIO-Bootcamps
   ```
2. Entre na pasta do bootcamp e do desafio desejado (exemplo: POO em C#):
   ```bash
   cd wex-desenvolvimento-dotnet-qa/trilha-net-poo-desafio
   dotnet test
   dotnet run
   ```

---

<div align="center">
  Desenvolvido por <strong>Wallax Figueiredo (WallCod)</strong> · Digital Innovation One (DIO)
</div>

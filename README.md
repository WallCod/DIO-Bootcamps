<div align="center">

# DIO Bootcamps & Desafios — WallCod

Repositório centralizado com projetos, desafios práticos e laboratórios desenvolvidos nos bootcamps e formações da [Digital Innovation One (DIO)](https://www.dio.me/), organizados por trilha/bootcamp.

![C#](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)
![CSS3](https://img.shields.io/badge/CSS3-1572B6?style=for-the-badge&logo=css3&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)
![DIO](https://img.shields.io/badge/DIO-Bootcamps-FF4B4B?style=for-the-badge)

</div>

## Sobre

Monorepo criado para manter o portfólio GitHub limpo e navegável, concentrando cada bootcamp ou formação da DIO em sua própria pasta, com projetos isolados, testes automatizados e documentação individual.

## Bootcamps e Trilhas

| Bootcamp / Formação | Stack Principal | Desafios | Pasta |
| :--- | :--- | :--- | :--- |
| 🚀 WEX — Desenvolvimento .NET e QA | C# 12 · .NET 8.0 · xUnit | 3 | [`wex-desenvolvimento-dotnet-qa/`](./wex-desenvolvimento-dotnet-qa/) |
| 🎨 Formação Front-end DIO | HTML5 · CSS3 · JavaScript | 1 | [`formacao-frontend-dio/`](./formacao-frontend-dio/) |

## Catálogo de Desafios

| Bootcamp / Trilha | Desafio | Descrição | Código |
| :--- | :--- | :--- | :--- |
| WEX (.NET & QA) | Sistema de Estacionamento | Aplicação de console para cadastro, listagem, remoção e cálculo de tarifas de veículos em C#/.NET 8. | [`trilha-net-fundamentos-desafio`](./wex-desenvolvimento-dotnet-qa/trilha-net-fundamentos-desafio/) |
| WEX (.NET & QA) | Sistema de Hospedagem de Hotel | Gerenciamento de suítes, hóspedes, validação de capacidade, desconto progressivo (10% em 10+ dias) e testes xUnit. | [`trilha-net-explorando-desafio`](./wex-desenvolvimento-dotnet-qa/trilha-net-explorando-desafio/) |
| WEX (.NET & QA) | Abstraindo um Celular com POO | Modelagem orientada a objetos com classe abstrata `Smartphone`, herança (`Nokia`, `Iphone`), polimorfismo e testes xUnit. | [`trilha-net-poo-desafio`](./wex-desenvolvimento-dotnet-qa/trilha-net-poo-desafio/) |
| Front-end DIO | Portfólio Front-end do Zero | Página de portfólio responsiva com alternância de tema e seções interativas em HTML, CSS e JS. | [`dio-lab-portfolio`](./formacao-frontend-dio/dio-lab-portfolio/) |

## Arquitetura do Repositório

```text
DIO-Bootcamps/
├── wex-desenvolvimento-dotnet-qa/
│   ├── trilha-net-fundamentos-desafio/   # Sistema de Estacionamento (C#/.NET 8)
│   ├── trilha-net-explorando-desafio/    # Sistema de Hospedagem de Hotel (C#/.NET 8 + xUnit)
│   ├── trilha-net-poo-desafio/           # Sistema de Smartphones com POO (C#/.NET 8 + xUnit)
│   └── README.md                         # Índice do bootcamp WEX
├── formacao-frontend-dio/
│   ├── dio-lab-portfolio/                # Portfólio Front-end (HTML/CSS/JS)
│   └── README.md                         # Índice dos labs de Front-end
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

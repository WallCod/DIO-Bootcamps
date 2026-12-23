<div align="center">

# Abstraindo um Celular com POO — DIO Trilha .NET

Aplicação de console em C#/.NET 8 modelando um sistema de smartphones com abstração, herança, encapsulamento e polimorfismo para diferentes marcas (`Nokia` e `Iphone`).

![C#](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![DIO](https://img.shields.io/badge/DIO-WEX_.NET_%26_QA-FF4B4B?style=for-the-badge)

</div>

## Sobre

Desafio prático do módulo **Programação Orientada a Objetos** da Trilha .NET da [Digital Innovation One (DIO)](https://www.dio.me/) (Bootcamp WEX). A solução abstrai comportamentos comuns na classe base `Smartphone` e delega a instalação de aplicativos para implementações específicas em `Nokia` e `Iphone`.

## Funcionalidades

| Funcionalidade | Descrição |
| :--- | :--- |
| 🧩 Abstração (`Smartphone`) | Classe abstrata que centraliza estado e ações comuns (`Ligar` e `ReceberLigacao`) e exige implementação de `InstalarAplicativo`. |
| 🔒 Encapsulamento | `Numero` exposto como propriedade pública; `Modelo`, `IMEI` e `Memoria` encapsulados como privados conforme o diagrama de classes. |
| 📱 Herança e Polimorfismo | `Nokia` e `Iphone` herdam de `Smartphone` e sobrescrevem `InstalarAplicativo(string nomeApp)` com comportamento próprio por plataforma. |
| 🛡️ Validação defensiva | Construtor e método de instalação rejeitam strings vazias e memória menor ou igual a zero com exceções explícitas. |

## Diagrama de Classe

![Diagrama de classes Smartphone](Imagens/diagrama.png)

## Stack

| Camada | Tecnologia |
| :--- | :--- |
| Linguagem | C# 12 |
| Runtime / SDK | .NET 8.0 (`net8.0`) |
| Testes | xUnit (`DesafioPOO.Tests`) |
| Interface | Console CLI (UTF-8) |

## Arquitetura

```text
trilha-net-poo-desafio/
├── Imagens/
│   └── diagrama.png                  # Diagrama de classes oficial do desafio
├── Models/
│   ├── Smartphone.cs                 # Classe abstrata base (Numero, Modelo, IMEI, Memoria)
│   ├── Nokia.cs                      # Implementação concreta para aparelhos Nokia
│   └── Iphone.cs                     # Implementação concreta para aparelhos iPhone
├── DesafioPOO.Tests/
│   ├── DesafioPOO.Tests.csproj
│   └── SmartphoneTests.cs            # Suíte xUnit cobrindo contrato POO, polimorfismo e validações
├── DesafioPOO.csproj                 # Projeto console .NET 8.0
├── DesafioPOO.sln                    # Solution unindo app e testes
├── Program.cs                        # Demonstração com instâncias Nokia e iPhone
└── README.md
```

## Como rodar localmente

1. Clone o repositório e acesse a pasta do desafio:
   ```bash
   git clone https://github.com/WallCod/DIO-Bootcamps.git
   cd DIO-Bootcamps/wex-desenvolvimento-dotnet-qa/trilha-net-poo-desafio
   ```
2. Execute a aplicação:
   ```bash
   dotnet run
   ```

## Comandos úteis

| Comando | O que faz |
| :--- | :--- |
| `dotnet build` | Compila a solution (`DesafioPOO.sln`) e verifica erros/warnings. |
| `dotnet test` | Executa a suíte de testes unitários xUnit (`DesafioPOO.Tests`). |
| `dotnet run --project DesafioPOO.csproj` | Compila e executa os cenários de demonstração no console. |

---

<div align="center">
  Desenvolvido por <strong>Wallax Figueiredo (WallCod)</strong> · <a href="../README.md">Bootcamp WEX (.NET & QA)</a> · <a href="../../README.md">DIO Bootcamps</a>
</div>

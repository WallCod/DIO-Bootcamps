<div align="center">

# Sistema de Estacionamento — DIO Trilha .NET Fundamentos

Aplicação de console em C#/.NET para gerenciamento de veículos estacionados, cálculo de tarifas e listagem interativa.

![C#](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![DIO](https://img.shields.io/badge/DIO-Trilha_.NET-FF4B4B?style=for-the-badge)

</div>

## Sobre

Projeto prático do módulo de Fundamentos da Trilha .NET da [Digital Innovation One (DIO)](https://www.dio.me/). Implementa a classe `Estacionamento` e um menu interativo no console para cadastrar veículos, calcular o valor total por permanência (`precoInicial + precoPorHora * horas`), remover placas e listar veículos ativos com validação de entrada.

## Funcionalidades

| Funcionalidade | Descrição |
| :--- | :--- |
| 🚗 Cadastrar veículo | Lê e normaliza a placa, bloqueando entradas vazias ou placas já estacionadas. |
| 🧾 Remover veículo | Localiza a placa (case-insensitive), valida as horas estacionadas, calcula `precoInicial + precoPorHora * horas` e remove o veículo. |
| 📋 Listar veículos | Exibe todos os veículos estacionados ou informa quando o pátio está vazio. |
| 🛡️ Validação de entrada | Protege preços iniciais, preço por hora e horas contra valores negativos ou não numéricos. |

## Diagrama de Classe

![Diagrama de classe estacionamento](diagrama_classe_estacionamento.png)

## Stack

| Camada | Tecnologia |
| :--- | :--- |
| Linguagem | C# |
| Runtime / SDK | .NET 8.0 (`net8.0`) |
| Interface | Console CLI (UTF-8) |

## Arquitetura

```text
trilha-net-fundamentos-desafio/
├── DesafioFundamentos/
│   ├── Models/
│   │   └── Estacionamento.cs      # Regra de negócio (adicionar, remover, listar)
│   ├── DesafioFundamentos.csproj  # Configuração do projeto .NET 8.0
│   └── Program.cs                 # Menu interativo e entrada de tarifas
├── diagrama_classe_estacionamento.png
└── README.md
```

## Como rodar localmente

1. Clone o repositório e acesse a pasta do desafio:
   ```bash
   git clone https://github.com/WallCod/DIO-Bootcamps.git
   cd DIO-Bootcamps/wex-desenvolvimento-dotnet-qa/trilha-net-fundamentos-desafio
   ```
2. Compile e execute a aplicação:
   ```bash
   dotnet run --project DesafioFundamentos
   ```

## Comandos úteis

| Comando | O que faz |
| :--- | :--- |
| `dotnet build DesafioFundamentos` | Compila o projeto e valida erros/warnings. |
| `dotnet run --project DesafioFundamentos` | Compila e inicia o menu interativo do estacionamento. |

---

<div align="center">
  Desenvolvido por <strong>Wallax Figueiredo (WallCod)</strong> · Desafio DIO Trilha .NET Fundamentos
</div>

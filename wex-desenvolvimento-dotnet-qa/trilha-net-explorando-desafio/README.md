<div align="center">

# Sistema de Hospedagem de Hotel — DIO Trilha .NET Explorando C#

Aplicação de console em C#/.NET para gerenciamento de reservas de hotel, validação de capacidade de suítes e cálculo de diárias com desconto progressivo.

![C#](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![DIO](https://img.shields.io/badge/DIO-Trilha_.NET-FF4B4B?style=for-the-badge)

</div>

## Sobre

Projeto prático do módulo **Explorando a Linguagem C#** da Trilha .NET da [Digital Innovation One (DIO)](https://www.dio.me/) (Bootcamp WEX). Implementa o relacionamento entre `Pessoa`, `Suite` e `Reserva`, garantindo a validação de capacidade da suíte, contagem de hóspedes e desconto automático de 10% em reservas a partir de 10 dias.

## Funcionalidades

| Funcionalidade | Descrição |
| :--- | :--- |
| 🛏️ Cadastro de suíte | Associa uma `Suite` (tipo, capacidade e valor da diária) à reserva, protegendo contra referências nulas. |
| 👥 Cadastro de hóspedes | Valida se a capacidade da suíte comporta o total de hóspedes; lança `InvalidOperationException` caso exceda o limite. |
| 🔢 Contagem de hóspedes | `ObterQuantidadeHospedes()` retorna o total de hóspedes vinculados à reserva de forma segura contra listas nulas. |
| 💰 Cálculo de diária com desconto | `CalcularValorDiaria()` calcula `DiasReservados × Suite.ValorDiaria` e aplica **10% de desconto** automático para reservas com **10 dias ou mais**. |

## Diagrama de Classe

![Diagrama de classe hotel](diagrama_classe_hotel.png)

## Stack

| Camada | Tecnologia |
| :--- | :--- |
| Linguagem | C# 12 |
| Runtime / SDK | .NET 8.0 (`net8.0`) |
| Testes | xUnit (`DesafioProjetoHospedagem.Tests`) |
| Interface | Console CLI (UTF-8 / `pt-BR`) |

## Arquitetura

```text
trilha-net-explorando-desafio/
├── Models/
│   ├── Pessoa.cs                     # Modelo do hóspede (Nome, Sobrenome, NomeCompleto)
│   ├── Suite.cs                      # Modelo da suíte (TipoSuite, Capacidade, ValorDiaria)
│   └── Reserva.cs                    # Regras de negócio, encapsulamento defensivo e cálculo com desconto
├── DesafioProjetoHospedagem.Tests/
│   ├── DesafioProjetoHospedagem.Tests.csproj
│   └── ReservaTests.cs               # Suíte xUnit cobrindo regras de negócio e casos de borda
├── DesafioProjetoHospedagem.csproj   # Configuração do projeto .NET 8.0
├── DesafioProjetoHospedagem.sln      # Solution unindo app e testes
├── Program.cs                        # Demonstração dos cenários (padrão, desconto 10% e capacidade excedida)
├── diagrama_classe_hotel.png
└── README.md
```

## Como rodar localmente

1. Clone o repositório e acesse a pasta do desafio:
   ```bash
   git clone https://github.com/WallCod/DIO-Bootcamps.git
   cd DIO-Bootcamps/wex-desenvolvimento-dotnet-qa/trilha-net-explorando-desafio
   ```
2. Compile e execute a aplicação:
   ```bash
   dotnet run
   ```

## Comandos úteis

| Comando | O que faz |
| :--- | :--- |
| `dotnet build` | Compila a solution e valida erros ou warnings. |
| `dotnet test` | Executa a suíte de testes unitários (xUnit). |
| `dotnet run --project DesafioProjetoHospedagem.csproj` | Compila e executa os cenários de demonstração no console. |

---

<div align="center">
  Desenvolvido por <strong>Wallax Figueiredo (WallCod)</strong> · Desafio DIO Trilha .NET Explorando C# (Bootcamp WEX)
</div>

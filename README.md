# 🏨 Desafio — Trilha .NET: Explorando Modelos, Classes e Estruturas
Projeto em C# desenvolvido como parte da trilha .NET — Explorando Conceitos. O objetivo é praticar criação de classes, encapsulamento, regras de negócio e interação com o usuário via console, simulando um sistema simples de reservas de suítes.

[![Imagem de capa](https://github.com/robsonosbor/trilha-net-explorando-desafio/blob/main/screenshot.png)](/)


## OBJETIVO DO PROJETO
Implementar um sistema de reservas contendo:
- Pessoa: representa um hóspede.
- Suite: contém capacidade e valor da diária.
- Reserva: controla hóspedes, suíte, dias reservados e cálculo de diárias.

O programa apresenta um menu interativo no console, permitindo ao usuário:
- Cadastrar hóspedes
- Escolher uma suíte
- Definir número de dias reservados
- Visualizar informações
- Calcular valor total da reserva


## ESTRUTURA DO PROJETO
```plaintext
trilha-net-explorando-desafio/
├── Models/
│   ├── Pessoa.cs
│   ├── Suite.cs
│   └── Reserva.cs
├── Program.cs
├── trilha-net-explorando-desafio.csproj
└── README.md
```

## CLASSES PRINCIPAIS

Pessoa
- Propriedade: Nome

Suite
- Propriedades:
  - TipoSuite
  - Capacidade
  - ValorDiaria

Reserva
- Propriedades:
  - DiasReservados
  - Lista de hóspedes
  - Suíte associada
- Métodos:
  - CadastrarHospedes()
  - CadastrarSuite()
  - CalcularValorDiaria()
  - ReservarSuite()
- Regra de negócio:
  - Desconto de 10% para reservas acima de 10 dias.


## COMO EXECUTAR

Pré-requisitos:
- .NET 8 SDK instalado

Comandos:

git clone <url-do-repositorio>
cd trilha-net-explorando-desafio
dotnet run


## FUNCIONAMENTO DO PROGRAMA

Ao iniciar, o menu permite:
1. Definir suíte
2. Definir hóspedes
3. Informar dias reservados
4. Exibir informações atualizadas
5. Calcular valor total
6. Encerrar sistema


## APRENDIZADOS
- Criação de classes e objetos
- Encapsulamento
- List<T>
- Regras de negócio
- Interação via console
- Estruturação de projetos .NET


## TECNOLOGIAS
- C#
- .NET 8
- Console Application


## CONTRIBUIÇÕES
Sinta-se livre para abrir issues e sugerir melhorias.


## LICENÇA
Projeto de uso educativo, livre para modificações.

Feito com dedicação na trilha .NET.

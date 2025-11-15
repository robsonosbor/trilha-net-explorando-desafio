using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trilha_net_explorando_desafio.Models
{
  public class Reserva
  {
        public Reserva() { }
           
        public Reserva(int diasReservados)
    {
      DiasReservados = diasReservados;
    }


    public List<Pessoa> Hospedes { get; set; }
    public int DiasReservados { get; set; }
    public Suite Suite { get; set; }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    {
      if (Suite == null)
      {
        throw new Exception("Nenhuma suíte foi associada à reserva!");
      }

      bool acomodaTodos = (Suite.Capacidade >= hospedes.Count());

      if (acomodaTodos)
      {
        Hospedes = hospedes;
      }
      else
      {
        throw new Exception("A quantidade de hóspedes não pode exceder a capacidade da suíte!");
      }

    }
    public void CadastrarSuite(Suite suite)
    {
      Suite = suite;
    }

    public int ObterQuantidadeHospedes()
    {
      return Hospedes.Count;
    }

    public Decimal CalcularValorDiaria()
    {
      decimal total = DiasReservados * Suite.ValorDiaria;

      if (DiasReservados >= 10)
      {
        return total * 0.90m;
      }
      else
      {
        return total;
      }
    }

    public void ReservarSuite()
    {
            Console.OutputEncoding = Encoding.UTF8;

            List<Pessoa> hospedes = new List<Pessoa>();

            Suite suite = new Suite();

            int escolha = 0;

            while (true)
            {
                Console.WriteLine("** BEM VINDO AO SISTEMA DE RESERVAS **\n"
                                  + "\n Escolha uma opção:\n"
                                  + "\n 1 - Cadastrar Suíte"
                                  + "\n 2 - Fazer Reserva"
                                  + "\n 3 - Encerrar Sistema"
                                  );
                escolha = Convert.ToInt32(Console.ReadLine());

                switch (escolha)
                {
                    case 1:
                        Console.Clear();

                        suite.Capacidade = 0;

                        Console.WriteLine("Qual o tipo da suite?");
                        suite.TipoSuite = Console.ReadLine();

                        Console.WriteLine("Qual a capacidade?");
                        suite.Capacidade = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Qual o valor da diária dessa suíte?");
                        suite.ValorDiaria = Convert.ToDecimal(Console.ReadLine());
                        Console.Clear();

                        break;


                    case 2:
                        if (suite == null || suite.Capacidade == 0)
                        {
                            Console.WriteLine("Nenhuma suíte cadastrada! Cadastre primeiro (opção 2).");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }

                        Console.Clear();
                        int contador = 0;
                        Console.WriteLine("Digite a quantidade de hóspedes: ");
                        contador = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Digite a quantidade de dias: ");
                        int dias = Convert.ToInt32(Console.ReadLine());


                        hospedes.Clear();

                        for (int i = 0; i < contador; i++)
                        {
                            Pessoa pessoa = new Pessoa();
                            Console.WriteLine($"Digite o nome do hóspede {i + 1}: ");
                            pessoa.Nome = Console.ReadLine();

                            hospedes.Add(pessoa);
                        }

                        Reserva reserva = new Reserva(diasReservados: dias);
                        reserva.CadastrarSuite(suite);
                        reserva.CadastrarHospedes(hospedes);

                        Console.Clear();

                        Console.WriteLine("Sejam muito bem vindos:");
                        foreach (var h in hospedes)
                        {
                            Console.WriteLine($"Sr(a) {h.Nome}");
                        }
                        Console.WriteLine($"Valor da hospedagem: {reserva.CalcularValorDiaria().ToString("c")}");
                        Console.WriteLine($"Uma excelente estadia em nossa suíte {suite.TipoSuite}");

                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("Encerrando sistema...");
                        return;


                    default:
                        Console.WriteLine("Digite uma opção válida!");

                        break;
                }
            }

        }

    }
}
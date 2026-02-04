using System.Reflection;
using System.Reflection.PortableExecutable;

namespace PistaAeroporto
{
    class Aviao
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cor { get; set; }

        public Aviao(int id, string nome, string cor)
        {
            Id = id;
            Nome = nome;
            Cor = cor;
        }

        public Aviao()
        {
            Console.WriteLine("Digite o número identificador do avião");
            Id = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o nome do avião");
            Nome = Console.ReadLine();
            Console.WriteLine("Digite a cor do avião");
            Cor = Console.ReadLine();
        }

        public void Imprimir()
        {
            Console.WriteLine($"{Id} - {Nome} - {Cor}");
        }
    }

    class Celula
    {
        public Aviao Dado { get; set; }
        public Celula Prox { get; set; }

        public Celula(Aviao a)
        {
            Dado = a;
            Prox = null;
        }
    }

    class Fila
    {
        Celula Inicio, Fim;
        public int Qtd { get; set; }

        public Fila()
        {
            Inicio = Fim = new Celula(null);
            Qtd = 0;
        }
        public int Quantidade()
        {
            return Qtd;
        }

        public bool Empty()
        {
            return Inicio == Fim;
        }

        public void Enqueue(Aviao a)
        {
            Celula nova = new Celula(a);
            Fim.Prox = nova;
            Fim = nova;
            Qtd++;
        }

        public Aviao Dequeue()
        {
            if (Inicio == Fim)
            {
                return null;
            }
            Inicio = Inicio.Prox;
            Qtd--;
            return Inicio.Dado;
        }

        public void Imprimir()
        {
            Celula tmp = Inicio.Prox;
            while (tmp != null)
            {
                tmp.Dado.Imprimir();
                tmp = tmp.Prox;
            }
        }

        public void ImprimirPrimeiro()
        {
            Celula tmp = Inicio.Prox;
            tmp.Dado.Imprimir();
        }
    }

    internal class Program
    {
        static int Menu()
        {
            Console.WriteLine("### Pista de Decolagem ###");
            Console.WriteLine("1- Listar o número de aviões aguardando na fila de decolagem");
            Console.WriteLine("2- Autorizar a decolagem do primeiro avião");
            Console.WriteLine("3- Adicionar um avião à fila de espera");
            Console.WriteLine("4- Listar todos os aviões na fila de espera");
            Console.WriteLine("5- Listar as características do primeiro avião da fila");
            Console.WriteLine("0- Sair");
            Console.Write("Digite uma opção: ");
            int opcao = int.Parse(Console.ReadLine());

            return opcao;
        }

        static void Main()
        {
            Fila Pista = new Fila();
            int opcao = 0;

            do
            {
                opcao = Menu();

                switch (opcao)
                {
                    case 0:
                        break;

                    case 1:
                        Console.WriteLine($"{Pista.Quantidade()} avião/aviões aguardando na fila de decolagem.");
                        break;

                    case 2:
                        if(Pista.Empty())
                        {
                            Console.WriteLine("Fila de decolagem vazia.");
                        }
                        Aviao decolou = Pista.Dequeue();
                        Console.WriteLine($"O avião {decolou.Nome} decolou.");
                        break;

                    case 3:
                        Aviao a = new Aviao();
                        Pista.Enqueue(a);
                        Console.WriteLine($"O avião foi adicionado.");
                        break;

                    case 4:
                        Pista.Imprimir();
                        break;

                    case 5:
                        Pista.ImprimirPrimeiro();
                        break;
                }
            }while (true);

        }
    }
}

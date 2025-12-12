using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace atividade12._12
{
    public class Produto
    
        
    {
    public int Id { get; set; }
    public string Nome { get; set; }
    public double Preco { get; set; }
    public int Estoque { get; set; }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"ID: {Id} | Nome: {Nome} | Preço: R$ {Preco:F2} | Estoque: {Estoque}");
    }

    public void AdicionarEstoque(int qtd)
    {
        Estoque += qtd;
    }

    public bool RemoverEstoque(int qtd)
    {
        if (qtd > Estoque)
        {
            return false;
        }

        Estoque -= qtd;
        return true;
    }
}

class Program
{
    static void Main()
    {
        List<Produto> produtos = new List<Produto>();

        produtos.Add(new Produto { Id = 1, Nome = "Mouse", Preco = 50.00, Estoque = 20 });
        produtos.Add(new Produto { Id = 2, Nome = "Teclado", Preco = 120.00, Estoque = 15 });
        produtos.Add(new Produto { Id = 3, Nome = "Monitor", Preco = 850.00, Estoque = 8 });

        int opcao = 0;

        while (opcao != 6)
        {
            Console.WriteLine("\n========= MENU =========");
            Console.WriteLine("1 - Listar produtos");
            Console.WriteLine("2 - Adicionar produto");
            Console.WriteLine("3 - Buscar por nome");
            Console.WriteLine("4 - Aumentar estoque");
            Console.WriteLine("5 - Diminuir estoque");
            Console.WriteLine("6 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            Console.WriteLine();

            switch (opcao)
            {
                case 1: 
                    Console.WriteLine("=== LISTA DE PRODUTOS ===");
                    foreach (var p in produtos)
                        p.ExibirInformacoes();
                    break;

                case 2: 
                    Produto novo = new Produto();

                 Console.Write("ID: ");
int id;
while (!int.TryParse(Console.ReadLine(), out id))
{
    Console.Write("Valor inválido! Digite um ID válido: ");
}
novo.Id = id;

Console.Write("Nome: ");
novo.Nome = Console.ReadLine();

Console.Write("Preço: ");
double preco;
while (!double.TryParse(Console.ReadLine(), out preco))
{
    Console.Write("Valor inválido! Digite o preço novamente: ");
}
novo.Preco = preco;

Console.Write("Estoque inicial: ");
int est;
while (!int.TryParse(Console.ReadLine(), out est))
{
    Console.Write("Valor inválido! Digite o estoque novamente: ");
}
novo.Estoque = est;


                    produtos.Add(novo);
                    Console.WriteLine("Produto adicionado com sucesso!");
                    break;

                case 3: 
                    Console.Write("Digite parte do nome: ");
                    string busca = Console.ReadLine().ToLower();

                    Console.WriteLine("=== RESULTADOS ===");
                    bool encontrado = false;

                    foreach (var p in produtos)
                    {
                        if (p.Nome.ToLower().Contains(busca))
                        {
                            p.ExibirInformacoes();
                            encontrado = true;
                        }
                    }

                    if (!encontrado)
                        Console.WriteLine("Nenhum produto encontrado.");
                    break;

                case 4: 
                    Console.Write("Digite o ID do produto: ");
                    int idAdd = int.Parse(Console.ReadLine());

                    Produto prodAdd = produtos.Find(p => p.Id == idAdd);

                    if (prodAdd == null)
                    {
                        Console.WriteLine("Produto não encontrado!");
                        break;
                    }

                    Console.Write("Quantidade para adicionar: ");
                    int qtdAdd = int.Parse(Console.ReadLine());

                    if (qtdAdd <= 0)
                    {
                        Console.WriteLine("Quantidade inválida!");
                        break;
                    }

                    prodAdd.AdicionarEstoque(qtdAdd);
                    Console.WriteLine("Estoque atualizado!");
                    break;

                case 5: 
                    Console.Write("Digite o ID do produto: ");
                    int idRem = int.Parse(Console.ReadLine());

                    Produto prodRem = produtos.Find(p => p.Id == idRem);

                    if (prodRem == null)
                    {
                        Console.WriteLine("Produto não encontrado!");
                        break;
                    }

                    Console.Write("Quantidade para remover: ");
                    int qtdRem = int.Parse(Console.ReadLine());

                    if (qtdRem <= 0)
                    {
                        Console.WriteLine("Quantidade inválida!");
                        break;
                    }

                    if (!prodRem.RemoverEstoque(qtdRem))
                        Console.WriteLine("Erro: quantidade maior que o estoque atual!");
                    else
                        Console.WriteLine("Estoque atualizado!");
                    break;

                case 6:
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}
}
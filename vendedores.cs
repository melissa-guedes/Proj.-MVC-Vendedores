using System;
using System.Collections.Generic;

class Venda
{
    public int Qtde { get; private set; }
    public double Valor { get; private set; }

    public Venda(int qtde, double valor)
    {
        Qtde = qtde;
        Valor = valor;
    }

    public double ValorMedio()
    {
        return Qtde > 0 ? Valor / Qtde : 0;
    }
}

class Vendedor
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public double PercComissao { get; private set; }
    private Venda[] asVendas;

    public Vendedor(int id, string nome, double percComissao)
    {
        Id = id;
        Nome = nome;
        PercComissao = percComissao;
        asVendas = new Venda[31]; // vendas por dia
    }

    public void RegistrarVenda(int dia, Venda venda)
    {
        if (dia < 1 || dia > 31)
            throw new ArgumentException("Dia inválido!");
        asVendas[dia - 1] = venda;
    }

    public double ValorVendas()
    {
        double total = 0;
        foreach (var v in asVendas)
        {
            if (v != null) total += v.Valor;
        }
        return total;
    }

    public double ValorComissao()
    {
        return ValorVendas() * PercComissao / 100.0;
    }

    public double ValorMedioDiario()
    {
        double soma = 0;
        int dias = 0;
        foreach (var v in asVendas)
        {
            if (v != null)
            {
                soma += v.ValorMedio();
                dias++;
            }
        }
        return dias > 0 ? soma / dias : 0;
    }

    public bool TemVendas()
    {
        foreach (var v in asVendas)
        {
            if (v != null) return true;
        }
        return false;
    }
}

class Vendedores
{
    private List<Vendedor> osVendedores;
    private int max;

    public Vendedores(int max = 10)
    {
        this.max = max;
        osVendedores = new List<Vendedor>();
    }

    public bool AddVendedor(Vendedor v)
    {
        if (osVendedores.Count >= max) return false;
        osVendedores.Add(v);
        return true;
    }

    public bool DelVendedor(int id)
    {
        Vendedor v = osVendedores.Find(x => x.Id == id);
        if (v != null && !v.TemVendas())
        {
            osVendedores.Remove(v);
            return true;
        }
        return false;
    }

    public Vendedor SearchVendedor(int id)
    {
        return osVendedores.Find(x => x.Id == id);
    }

    public double ValorVendas()
    {
        double total = 0;
        foreach (var v in osVendedores)
        {
            total += v.ValorVendas();
        }
        return total;
    }

    public double ValorComissao()
    {
        double total = 0;
        foreach (var v in osVendedores)
        {
            total += v.ValorComissao();
        }
        return total;
    }

    public List<Vendedor> Listar()
    {
        return osVendedores;
    }
}

class Program
{
    static void Main()
    {
        Vendedores vendedores = new Vendedores(10);
        int opcao;
        do
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Cadastrar vendedor");
            Console.WriteLine("2. Consultar vendedor");
            Console.WriteLine("3. Excluir vendedor");
            Console.WriteLine("4. Registrar venda");
            Console.WriteLine("5. Listar vendedores");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Id: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Nome: ");
                    string nome = Console.ReadLine();
                    Console.Write("Percentual de comissão: ");
                    double perc = double.Parse(Console.ReadLine());
                    Vendedor v = new Vendedor(id, nome, perc);
                    if (vendedores.AddVendedor(v))
                        Console.WriteLine("Vendedor cadastrado!");
                    else
                        Console.WriteLine("Limite de vendedores atingido!");
                    break;

                case 2:
                    Console.Write("Id do vendedor: ");
                    id = int.Parse(Console.ReadLine());
                    v = vendedores.SearchVendedor(id);
                    if (v != null)
                    {
                        Console.WriteLine($"Id: {v.Id}, Nome: {v.Nome}");
                        Console.WriteLine($"Total vendas: {v.ValorVendas():C2}");
                        Console.WriteLine($"Comissão: {v.ValorComissao():C2}");
                        Console.WriteLine($"Valor médio diário: {v.ValorMedioDiario():C2}");
                    }
                    else Console.WriteLine("Vendedor não encontrado!");
                    break;

                case 3:
                    Console.Write("Id do vendedor: ");
                    id = int.Parse(Console.ReadLine());
                    if (vendedores.DelVendedor(id))
                        Console.WriteLine("Vendedor excluído!");
                    else
                        Console.WriteLine("Não foi possível excluir (verifique se tem vendas ou se existe).");
                    break;

                case 4:
                    Console.Write("Id do vendedor: ");
                    id = int.Parse(Console.ReadLine());
                    v = vendedores.SearchVendedor(id);
                    if (v != null)
                    {
                        Console.Write("Dia (1-31): ");
                        int dia = int.Parse(Console.ReadLine());
                        Console.Write("Quantidade: ");
                        int qtd = int.Parse(Console.ReadLine());
                        Console.Write("Valor total: ");
                        double valor = double.Parse(Console.ReadLine());
                        v.RegistrarVenda(dia, new Venda(qtd, valor));
                        Console.WriteLine("Venda registrada!");
                    }
                    else Console.WriteLine("Vendedor não encontrado!");
                    break;

                case 5:
                    double totalVendas = 0, totalComissao = 0;
                    foreach (var vend in vendedores.Listar())
                    {
                        Console.WriteLine($"Id: {vend.Id}, Nome: {vend.Nome}, Vendas: {vend.ValorVendas():C2}, Comissão: {vend.ValorComissao():C2}");
                        totalVendas += vend.ValorVendas();
                        totalComissao += vend.ValorComissao();
                    }
                    Console.WriteLine($"TOTAL VENDAS: {totalVendas:C2}, TOTAL COMISSÕES: {totalComissao:C2}");
                    break;
            }

        } while (opcao != 0);
    }
}

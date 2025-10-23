// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");


string nome;
int n1;
int n2;

Console.WriteLine("digite seu nome");
nome = Console.ReadLine();

Console.WriteLine("digite seu primeiro numero");
n1 = int.Parse(Console.ReadLine());

Console.WriteLine("digite seu segundo numero");
n2 = int.Parse(Console.ReadLine());

Console.WriteLine(nome);

if (n1 > n2)
{
    Console.WriteLine("numero 1 é maior");
}
else if (n1 < n2)
{
    Console.WriteLine("numero 2 é maior");
}
else
{
    Console.WriteLine("Os dois números são iguais");
}
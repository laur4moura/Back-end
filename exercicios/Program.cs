// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");


double nota1, nota2, nota3, nota4;

Console.WriteLine("Digite a primeira nota:");
nota1 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite a segunda nota:");
nota2 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite a terceira nota:");
nota3 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite a quarta nota:");
nota4 = double.Parse(Console.ReadLine());


double mediaFinal = (nota1 + nota2 + nota3 + nota4) / 4;
Console.WriteLine("Sua média é:" + (mediaFinal));


if (mediaFinal >= 7.0)
{
    Console.WriteLine("Aprovado");
}
else if (mediaFinal >= 5.0 && mediaFinal < 7.0)
{
    Console.WriteLine("Recuperação");
}
else
{
    Console.WriteLine("Reprovado");
}


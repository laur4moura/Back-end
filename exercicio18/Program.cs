
string Cargo;
double salario, aumento, salario_reajustado;

Console.WriteLine("Digite o seu cargo:");
Cargo = (Console.ReadLine());
Console.WriteLine("Digite o seu salário:");
salario = double.Parse(Console.ReadLine());

if (Cargo == "producao")
{
    aumento = salario * (6.5 / 100);
    salario_reajustado = salario + aumento;
    Console.WriteLine($"Seu Salário reajustado é de :" + salario_reajustado);
}

else if(Cargo == "Adiministrativo")
{
    aumento = salario * (7.5 / 100);
    salario_reajustado = salario + aumento;
    Console.WriteLine($"Seu Salário reajustado é de :" + salario_reajustado);
}

else 
{
    aumento = salario * (12 / 100);
    salario_reajustado = salario + aumento;
    Console.WriteLine($"Seu Salário reajustado é de :" + salario_reajustado);
}



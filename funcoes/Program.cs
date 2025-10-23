Console.WriteLine($"Digite o seu nome");
string nome = Console.ReadLine();
Console.WriteLine($"Digite o seu sobrenome");
string sobrenome = Console.ReadLine();

Console.WriteLine($"ok, {nome}! Agora vamos dar as boas vindas a você!!");

Console.WriteLine($"Por favor escolha uma opção abaixo:");
Console.WriteLine($" 1- Saudar com nome");
Console.WriteLine($" 2- Saudar com sobrenome");
Console.WriteLine($" 3- Saudar com nome e sobrenome");
Console.WriteLine($" 0- Apenas saudação genérica");
Console.Clear();

int opcao = 0;

switch (opcao)
{
    case 0:
        SaudacaoGenerica();
        break;
    case 1:
        SaudacaoComNome(nome);
        break;
    case 2:
        SaudacaoComSobrenome(sobrenome);
        break;    
    case 3:
        string nomeCompleto = DevolveNomeCompleto(nome, sobrenome);
        Console.WriteLine($"Seja bem-vindo {nomeCompleto}");
        break; 
    default:
        break;
}


//função que escreve uma saudação de forma genérica 
void SaudacaoGenerica()
{
    Console.WriteLine($"Olá, seja bem vindo ao nosso programa, tenha um bom dia :)");
}

void SaudacaoComNome(string nomeRecebido)
{
    Console.WriteLine($"Seja bem vindo, {nomeRecebido}");
}

void SaudacaoComSobrenome(string sobrenomeRecebido)
{
    Console.WriteLine($"Seja bem vindo, {sobrenomeRecebido}");
}

string DevolveNomeCompleto(string nomeRecebido, string sobrenomeRecebido)
{
    return $"`{nomeRecebido } {sobrenomeRecebido}";
}
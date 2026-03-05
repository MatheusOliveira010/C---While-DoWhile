/* Console.WriteLine("5");
Console.WriteLine("4");
Console.WriteLine("3");
Console.WriteLine("2");
Console.WriteLine("1");
Console.WriteLine("A contagem chegou ao fim!");

int contador = 10;
while (contador >= 1)
{
    Console.WriteLine(contador);
    contador--;
}
Console.WriteLine("Contagem chogou ao fim!");

int contador = 10;
do
{
    Console.WriteLine(contador);
    contador--;
} while (contador >= 1);
Console.WriteLine("Contagem chogou ao fim!");*/

/*Console.WriteLine("SOMA DE VENDAS");
int valor, total = 0;

do
{
    Console.Write("Digite o valor da venda (ou 0 para encerrar): ");
    valor = int.Parse(Console.ReadLine());
    total += valor;
} while (valor != 0);
Console.WriteLine("Total de vendas do dia: R$" + total);
Console.WriteLine("");

Console.WriteLine("CONTROLE DE ESTOQUE");
int estoque = 0;

    Console.WriteLine("Deseja adicionar um produto ao estoque: ");
    Console.WriteLine("1 - SIM     /     2 - NÃO");
    int decisao = int.Parse(Console.ReadLine());

   while (decisao == 1)
{
    Console.Write("Quantidade que quer adicionar no estoque: ");
    int quantidade = Convert.ToInt32(Console.ReadLine());
    estoque = quantidade + estoque;
    Console.WriteLine($"Estoque atual agora é de: {estoque}");
    Console.WriteLine("");
    Console.WriteLine("Deseja adicionar um produto ao estoque: ");
    Console.WriteLine("1 - SIM     /     2 - NÃO");
    decisao = int.Parse(Console.ReadLine());
}
Console.WriteLine("Obrigado por usar nosso sistema de estoque!");

Console.WriteLine("NÚMERO SECRETO");
int secreto = 4;

Console.Write("Tente adivinhar o número secreto (1 entre 10): ");
int adivinhar = int.Parse(Console.ReadLine());

while (adivinhar != 4)
{
    Console.Write("Tente adivinhar o número secreto (1 entre 10): ");
    adivinhar = int.Parse(Console.ReadLine());
}
Console.WriteLine("Parabéns, você acertou!");

Console.WriteLine("BUSCANDO EM UMA LISTA");

List<string> nomes = new List<string>() { "Matheus", "Mariane", "Josiane", "Wendeir", "Karen" };

Console.Write("Digite o nome do aluno: ");
string nomeBusca = Console.ReadLine();
int i = 0;
bool encontrado = false;

while (i < nomes.Count)
{
    if (nomes[i] == nomeBusca)
    {
        encontrado = true;
        break;
    }
    i++;
}

if (encontrado)
{
    Console.WriteLine($"Aluno encontrado na posição: {i}");
} else {
    Console.WriteLine("Aluno não está presente na lista");
}

using System.Collections;

Console.WriteLine("SENHAS DE ATENDIMENTO");

Queue<string> filaSenhas = new Queue<string>(); //Fila de senhas
int contador = 0;
int opcao;

do
{
    Console.WriteLine("1 - Gerar nova senha");
    Console.WriteLine("2 - Chamar próxima senha");
    Console.WriteLine("3 - Sair");
    Console.Write("O que você deseja: ");
    opcao = int.Parse(Console.ReadLine());
    Console.WriteLine("");

    switch (opcao)
    {
        case 1:
            contador++;
            string senha = contador.ToString("D3");
            filaSenhas.Enqueue(senha); // Adiciona na fila
            Console.WriteLine($"Senha gerada é: {senha}");
            break;
        case 2:
            if (filaSenhas.Count > 0)
            {
                string proxima = (string)filaSenhas.Dequeue();
                Console.WriteLine($"Chamando nova senha: {proxima}");
            } else
            {
                Console.WriteLine("Nenhuma senha disponível.");
            }
            break;
        case 3:
            Console.WriteLine("Encerrando sistema");
            break;
        default:
            Console.WriteLine("Opção inválida, tente novamente!");
            break;
    }
} while (opcao != 3); // Repete o sistema até escolher a opção 3 - Sair. */

Console.WriteLine("CONVERSOR DE TEMPERATURA");

int opcao;
int conversaocelsius, conversaofahrenheint;

do
{
    Console.WriteLine("1 - Celsius para Fahrenheint");
    Console.WriteLine("2 - Fahrenheint para Celsius");
    Console.WriteLine("3 - Sair");
    Console.Write("Escolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Write("Informe a temperatura em Celsius: ");
            int celsius = int.Parse(Console.ReadLine());
            conversaocelsius = (celsius * 9 / 5) + 32;
            Console.WriteLine($"{celsius} equivalem a {conversaocelsius} °F");
            Console.WriteLine("");
            break;
        case 2:
            Console.Write("Informe a temperatura em fahrenheint: ");
            int fahrenheint = int.Parse(Console.ReadLine());
            conversaofahrenheint = (fahrenheint - 32) * 5 / 9;
            Console.WriteLine($"{fahrenheint} equivalem a {conversaofahrenheint} °C");
            Console.WriteLine("");
            break;
        case 3:
            Console.WriteLine("Encerrando aplicativo");
            break;
        default:
            Console.WriteLine("Operação inválida!");
            Console.WriteLine("");
            break;
    }
} while (opcao != 3);











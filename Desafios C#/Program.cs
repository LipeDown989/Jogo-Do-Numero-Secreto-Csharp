Random aleatorio = new Random();
int numeroSecreto = aleatorio.Next(1,101);

do
{
    Console.Write("Digite um número entre 1 e 100: ");
    int chute = int.Parse(Console.ReadLine());

    if (chute == numeroSecreto)
    {
        Console.WriteLine("O jogo acabou. Você acertou o número secreto!");
        break;
    }
    else if (chute > numeroSecreto)
    {
        Console.WriteLine("Você errou! O número é menor que " + chute);
    } else {
        Console.WriteLine("Você errou! O número é maior que " + chute);
            }

} while (true);

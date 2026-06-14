using System;
class Program
{
    static void Main()
    {
        // --- Plataforma de jogos de console ---

        // Variáveis para jogos
        Random random = new();
        int playerLife = 30;
        int enemyLife = 30;


        // Variáveis para acesso de dados
        string? readResult;
        string menuSelection = "";
        int coins = 150;

        // flag
        bool exitProgram = false;

        do
        {
            // Se não tiver mais moedas
            if (coins <= 10)
            {
                Console.WriteLine("Sem moedas disponíveis para jogos");
                Console.ReadLine();
                break;
            }
            // Display menu
            Console.Clear();
            Console.WriteLine(" === Jogos ===");
            Console.WriteLine("1. Jogo de adivinhação");
            Console.WriteLine("2. Mate o inimigo");
            Console.WriteLine("3. Jogo de dados");
            Console.WriteLine("4. Sair");
            Console.WriteLine($"Moedas: {coins}");

            // Manipulação de dados
            exitProgram = false;


            readResult = Console.ReadLine();
            if (readResult != null)
            {
                menuSelection = readResult.ToLower();
            }

            switch (menuSelection)
            {
                case "1":
                    // Minigame adivinhação de números
                    Console.Clear();
                    Console.WriteLine(" === MESTRE DO ADIVINHA ===");
                    Console.Write("Digite um número de 1 a 6: ");
                    readResult = Console.ReadLine();

                    int numRandom = random.Next(1, 7);
                    if (int.TryParse(readResult, out int num))
                    {
                        Console.WriteLine($"Número sorteado: {numRandom}");

                        if (num == numRandom)
                        {
                            coins += 20;
                            Console.WriteLine("+20 moedas. Pressione a tecla 'Enter' para sair");
                            Console.WriteLine($"Moedas: {coins}");
                            Console.ReadLine();

                        }
                        else
                        {
                            coins -= 10;
                            Console.WriteLine("-10  moedas, Pressione a tecla 'Enter' para sair");
                            Console.WriteLine($"Moedas restantes: {coins}");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine($@"""{readResult}"" não é um caractere válido");

                        Console.WriteLine("Pressione a tecla 'Enter' para sair");
                        Console.ReadLine();
                    }
                    break;

                case "2":
                    // Minigame rpg de dados
                    Console.Clear();
                    Console.WriteLine($"Sua vida: {playerLife}");
                    Console.WriteLine($"Vida inimigo: {enemyLife}");

                    Console.WriteLine();
                    Console.WriteLine("Pressione a tecla 'Enter' para girar o dado");
                    Console.ReadLine();

                    while (playerLife > 0 && enemyLife > 0)
                    {
                        do
                        {


                            int playerDice = random.Next(1, 11);
                            int enemyDice = random.Next(1, 11);

                            Console.WriteLine($"Seu Ataque: {playerDice}");
                            enemyLife -= playerDice;                            
                            Console.WriteLine($"Vida inimiga restante: {enemyLife}");

                            Console.WriteLine($"Ataque inimigo: {enemyDice}");
                            playerLife -= enemyDice;                            
                            Console.WriteLine($"Sua vida restante: {playerLife}");


                        } while (playerLife > 0 && enemyLife > 0);

                            if (enemyLife <= 0)
                        {
                            coins += 50;
                            Console.WriteLine("Você venceu! +50 moedas");

                            Console.WriteLine();
                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }

                        else
                        {
                            coins -= 20;
                            Console.WriteLine("Você perdeu, -20 moedas");

                            Console.WriteLine();
                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                    }

                    break;

                case "3":
                    // Minigame somatória de dados
                    Console.Clear();
                    
                    int roll1 = random.Next(1, 7);
                    int roll2 = random.Next(1, 7);
                    int roll3 = random.Next(1, 7);
                    int total = roll1 + roll2 + roll3;

                    Console.WriteLine("Pressione a tecla 'Enter' para girar os dados");
                    Console.ReadLine();

                    Console.WriteLine($"Dados: Dado1: {roll1}. Dado2: {roll2}. Dado3: {roll3}");
                    Console.WriteLine($"Total: {total}");

                    if (total >= 15)
                    {
                        Console.WriteLine("Você ganhou! +80 moedas");
                        coins += 80;
                        Console.WriteLine();

                        Console.WriteLine("Pressione a tecla 'Enter' para sair");
                        Console.ReadLine();
                    }
                    else {
                        Console.WriteLine("Você perdeu. -35 moedas");
                        coins -= 35;
                        Console.WriteLine();

                        Console.WriteLine("Pressione a tecla 'Enter' para sair");
                        Console.ReadLine();
                    }
                    break;

                case "4":
                    // Exit menu
                    exitProgram = true;
                    break;

                default:
                    break;
            }
        } while (exitProgram == false);
    }
}
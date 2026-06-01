List <string> games = new List<string>{"Minecraft","Fifa","GTA V","Devil May Cry",""};
List <string> generos = new List<string> {"Aventura","Esportes","Ação", "Hack and Slash","Aventura" };
List <string> plataformas = new List<string> { "PC", "PlayStation", "Xbox", "PS4","" };
List <double> notas = new List<double> { 9.5, 8.0, 9.0, 8.5,9.0 };

int opcao=0;
do 
{
    Console.Clear();
    Console.WriteLine("===Sistema de Cadastro de Jogos===");
    Console.WriteLine("1-Listar jogos");
    Console.WriteLine("2-Cadastrar jogo");
    Console.WriteLine("3-Editar jogo");
    Console.WriteLine("4-Sair");
    Console.WriteLine("Digite a opção desejada:");
    while(!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 4)
    {
        Console.WriteLine("Opção inválida. Digite um número entre 1 e 4:");
    }

    switch (opcao)
    {
        case 1:
            Console.WriteLine("===Lista de Jogos===");
            for (int i = 0; i < games.Count; i++)
            {
                Console.WriteLine($"{i + 1}- {games[i]} - {generos[i]} - {plataformas[i]} - Nota: {notas[i]}");
            }
            Console.WriteLine("Pressione enter para voltar ao menu...");
            Console.ReadKey();
            break;
        case 2:
            Console.WriteLine("===Cadastro de Jogo===");

            Console.WriteLine("Digite o nome do jogo:");
            string nome;
            while(string.IsNullOrWhiteSpace(nome = Console.ReadLine()))
            {
                Console.WriteLine("Nome do jogo não pode ser vazio. Digite o nome do jogo:");
            }

            Console.WriteLine("Digite o gênero do jogo:");
            string genero;
            while(string.IsNullOrWhiteSpace(genero = Console.ReadLine()))
            {
                Console.WriteLine("Gênero do jogo não pode ser vazio. Digite o gênero do jogo:");
            }

            Console.WriteLine("Digite a plataforma do jogo:");
            string plataforma;
            while(string.IsNullOrWhiteSpace(plataforma = Console.ReadLine()))
            {
                Console.WriteLine("Plataforma do jogo não pode ser vazio. Digite a plataforma do jogo:");
            }

            Console.WriteLine("Digite a nota do jogo:");
            double nota;
            while (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
            {
                Console.WriteLine("Nota inválida. Digite uma nota entre 0 e 10:");
            }

            games.Add(nome);
            generos.Add(genero);
            plataformas.Add(plataforma);
            notas.Add(nota);

            Console.WriteLine("Jogo cadastrado com sucesso!");
            Console.WriteLine("Pressione enter para voltar ao menu...");
            Console.ReadKey();
            break;
        case 3:
            Console.WriteLine("===Editar Jogo===");
            Console.WriteLine("Digite o número do jogo que deseja editar:");
            int numero;
            while (!int.TryParse(Console.ReadLine(), out numero) || numero < 1 || numero > games.Count)
            {
                Console.WriteLine("Número de jogo inválido. Digite um número entre 1 e " + games.Count + ":");
            }
            numero = numero - 1; // Ajusta para índice zero-based

            if (numero >= 0 && numero < games.Count)
            {
                Console.WriteLine($"Jogo selecionado: {games[numero]}");

                Console.WriteLine("Digite o novo nome do jogo:");
                while(string.IsNullOrWhiteSpace(games[numero] = Console.ReadLine()))
                {
                    Console.WriteLine("Nome do jogo não pode ser vazio. Digite o novo nome do jogo:");
                }

                Console.WriteLine("Digite o novo gênero do jogo:");
                while(string.IsNullOrWhiteSpace(generos[numero] = Console.ReadLine()))
                {
                    Console.WriteLine("Gênero do jogo não pode ser vazio. Digite o novo gênero do jogo:");
                }

                Console.WriteLine("Digite a nova plataforma do jogo:");
                while(string.IsNullOrWhiteSpace(plataformas[numero] = Console.ReadLine()))
                {
                    Console.WriteLine("Plataforma do jogo não pode ser vazio. Digite a nova plataforma do jogo:");
                }

                Console.WriteLine("Digite a nova nota do jogo:");
                double novaNota;
                while(!double.TryParse(Console.ReadLine(), out novaNota) || novaNota < 0 || novaNota > 10)
                {
                    Console.WriteLine("Nota inválida. Digite uma nota entre 0 e 10:");
                }
                notas[numero] = novaNota;
            }
            else
            {
                Console.WriteLine("Número de jogo inválido.");
            }
            Console.WriteLine("Pressione enter para voltar ao menu...");
            Console.ReadKey();
            break;
        case 4:
            Console.WriteLine("Saindo do sistema...");
            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }

} while(opcao != 4);

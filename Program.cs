namespace ToDoList
{
    class Program
    {
        //Tarefa para indicacar a construção da lista de tarefas, para que seja possível adicionar as tarefas a ela.
        public static List<Tarefa> ListaTarefas = new List<Tarefa>();
       

        static void Main(string[] args)
        {
            string option = "";

            while (option != "5") //5 = sair e encerra o programa
            {
                Console.Clear();
                Tarefa.MenuPrincipal();

                option = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(option))
                {
                    Console.WriteLine("Opção inválida! Pressione qualquer tecla para tentar de novo.");
                    Console.ReadKey();
                    continue;
                }

                //escolha-caso para opções do menu
                if (int.TryParse(option, out int optionInt))
                {

                    switch (optionInt)
                    {

                        //Lista de Tarefas
                        case 1:
                            Tarefa.ListarTarefas(true);

                            break;
                        //Adicionar Tarefa
                        case 2:
                            Tarefa.AdicionarTarefa();

                            break;

                        case 3:
                            Tarefa.AlterarStatusTarefa();
                            break;

                        case 4://EXCLUSÃO DE TAREFAS

                            Tarefa.ExcluirTarefa();

                            break;

                        case 5:
                            Console.WriteLine("A encerrar o programa...");
                            break;

                        default:
                            Console.WriteLine("Opção inválida! Pressione qualquer tecla para tentar de novo.");
                            Console.ReadKey();
                            break;
                    }
                }
                else {
                    Console.WriteLine("Esta não é uma opção do menu. Pressione qualquer tecla para tentar de novo.");
                    Console.ReadKey();
                }

            }


        }
    }
}
namespace ToDoList
{
    internal class Tarefa
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Status.Status TarefaStatus { get; set; }

        public DateTime Date { get; private set; }

        public DateOnly? ConclusionDate { get; set; }

        public Tarefa(string name, string description, Status.Status tarefa, DateTime date, DateOnly? conclusiondate)
        {
            Name = name;
            Description = description;
            TarefaStatus = tarefa;
            Date = DateTime.Now;
            ConclusionDate = conclusiondate;
        }


        public static void ListarTarefas(bool pausar = true) //bool como parametro para decidir se vai fazer a pausa para voltar p menu ou nao
        {
            Console.Clear();
            Console.WriteLine("**********LISTA DE TAREFAS**********");

            if (Program.ListaTarefas.Count == 0)
            {
                Console.WriteLine("Não há tarefas! Pressione qualquer tecla para voltar ao menu principal.");
                Console.ReadKey();
                return;
            }
            /* Count faz a contagem das bandas*/
            for (int i = 0; i < Program.ListaTarefas.Count; i++)
            {
                Tarefa t = Program.ListaTarefas[i];
                Console.WriteLine($"{i + 1}ª Tarefa  \nNome:{t.Name} \nDescrição: {t.Description} \nStatus da Tarefa: {t.TarefaStatus}" +
                    $"\nData de Criação: {t.Date} \nEstimativa de Término: {t.ConclusionDate}");
                Console.WriteLine("------------------------------------------------");

            }
            if (pausar == true)
            {
                Thread.Sleep(2000);
                Console.WriteLine("Digite qualquer tecla para voltar ao menu principal...");
                Console.ReadKey();
                return;
            }
        }

        public static void MenuPrincipal()
        {
            Console.WriteLine("Bem-vindo(a)! Escolha com sabedoria: ");
            Console.WriteLine("1- Listar TODAS as tarefas");
            Console.WriteLine("2- ADICIONAR nova tarefa");
            Console.WriteLine("3- Alterar STATUS de uma tarefa");
            Console.WriteLine("4- EXCLUIR uma tarefa");
            Console.WriteLine("5- Sair");

        }

        public static void AdicionarTarefa()

        {
            Console.Clear();
            Console.WriteLine("**********ADICIONAR TAREFA**********");
            Console.WriteLine("Digite o nome da tarefa: ");
            string name = Console.ReadLine();

            Console.WriteLine("Digite a descrição da tarefa: ");
            string description = Console.ReadLine();

            DateOnly? DataConvertida = null;
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now); //pega a data atual
            while (true)
            {
                Console.WriteLine("Informe a data estimada de término (DD/MM/AA) ou pressione [ENTER] para pular: ");
                string date = Console.ReadLine();

                if (string.IsNullOrEmpty(date))
                {
                    DataConvertida = null;
                    break;
                }
                if (DateOnly.TryParse(date, out DateOnly DataAuxiliar))//variavel temporaria
                {
                    if (DataAuxiliar < hoje)
                    {
                        Console.WriteLine(" ");
                        Console.WriteLine("A data de término não pode ser anterior a data atual! Tente novamente.");
                        Console.WriteLine(" ");

                        continue;
                    }

                    else
                    {
                        DataConvertida = DataAuxiliar;
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Data inválida! Escreva no formato DD/MM/AAAA");
                }
            }
            Tarefa NovaTarefa = new Tarefa(name, description, Status.Status.Pendente, DateTime.Now, DataConvertida);
            Program.ListaTarefas.Add(NovaTarefa);

            Console.WriteLine("Adicionando tarefa");
            int contador = 5;
            for (int i = 0; i < contador; i++)
            {
                Console.Write(".");
                Thread.Sleep(500);

            }
            Console.WriteLine("TAREFA ADICIONADA!");

            Thread.Sleep(2000);

            Console.WriteLine("Digite qualquer tecla para voltar ao menu principal...");
            Console.ReadKey();


        }



        public override string ToString()
        {
            return $"\nNome da Tarefa: {Name} \nDescrição: {Description} \nStatus: {TarefaStatus} \nData de Criação: {Date} \nPrazo: {ConclusionDate}";
        }


        public static void ExcluirTarefa()
        {
            Console.WriteLine("*******Excluir uma tarefa********");


            if (Program.ListaTarefas.Count == 0)
            {
                Console.WriteLine("Não há tarefas para excluir! Pressione qualquer tecla para voltar ao menu principal.");
                Console.ReadKey();
                return;

            }
            ListarTarefas(false); //apenas para listar as tarefas sem pausar, para que o usuário possa escolher qual excluir

            while (true)
            {
                Console.WriteLine("Qual tarefa deseja excluir? Digite o número correspondente: ");
                Console.WriteLine(" ");
                string Excluir = Console.ReadLine();



                //exclusao de tarefa
                if (int.TryParse(Excluir, out int posicao))
                {
                    if (posicao >= 1 && posicao <= Program.ListaTarefas.Count)
                    {
                        Program.ListaTarefas.RemoveAt(posicao - 1);

                        Console.WriteLine("Excluindo tarefa");
                        int contador = 5;
                        for (int i = 0; i < contador; i++)
                        {
                            Console.Write(".");
                            Thread.Sleep(500);

                        }
                        Console.WriteLine("Tarefa excluída com sucesso!");
                        Thread.Sleep(2000);
                        Console.WriteLine("Retornando ao menu principal...");
                        Thread.Sleep(3000);
                        break;

                    }
                    else
                    {
                        Console.WriteLine("Número inválido! Informe um número válido: ");
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida! Informe um NÚMERO: ");
                    continue;
                }


            }

        }

        public static void AlterarStatusTarefa()
        {
            Console.Clear();
            Console.WriteLine("*******Alterar STATUS de uma tarefa********");
            if (Program.ListaTarefas.Count == 0)
            {
                Console.WriteLine("Não há tarefas para alterar! Pressione qualquer tecla para voltar ao menu principal.");
                Console.ReadKey();
                return;
            }
            ListarTarefas(false);//apenas para listar as tarefas sem pausar, para que o usuário possa escolher qual excluir

            while (true)
            {
                Console.WriteLine("Qual tarefa deseja alterar o status? Digite o número correspondente: ");
                string Alterar = Console.ReadLine();

                if (int.TryParse(Alterar, out int posicao))
                {
                    if (posicao >= 1 && posicao <= Program.ListaTarefas.Count)
                    {
                        Tarefa TarefaSelecionada = Program.ListaTarefas[posicao - 1];
                        while (true)
                        {
                            Console.WriteLine("Selecione o novo status:");
                            Console.WriteLine("1 - Pendente");
                            Console.WriteLine("2 - Realizando");
                            Console.WriteLine("3 - Concluída");
                            string novaOpcao = Console.ReadLine();
                            switch (novaOpcao)
                            {
                                case "1":
                                    TarefaSelecionada.TarefaStatus = Status.Status.Pendente;
                                    Console.WriteLine("Alterando status da tarefa");
                                    int contador = 5;
                                    for (int i = 0; i < contador; i++)
                                    {
                                        Console.Write(".");
                                        Thread.Sleep(500);
                                    }
                                    Console.WriteLine(" ");
                                    Console.WriteLine($"TAREFA ATUALIZADA: {TarefaSelecionada}");
                                    Console.WriteLine(" ");
                                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
                                    Console.ReadKey();
                                    return;


                                case "2":
                                    TarefaSelecionada.TarefaStatus = Status.Status.Realizando;
                                    Console.WriteLine("Alterando status da tarefa");
                                    contador = 5;
                                    for (int i = 0; i < contador; i++)
                                    {
                                        Console.Write(".");
                                        Thread.Sleep(500);
                                    }
                                    Console.WriteLine(" ");
                                    Console.WriteLine($"TAREFA ATUALIZADA: {TarefaSelecionada}");
                                    Console.WriteLine(" ");
                                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
                                    Console.ReadKey();

                                    return;
                                case "3":
                                    TarefaSelecionada.TarefaStatus = Status.Status.Concluida;
                                    Console.WriteLine("Alterando status da tarefa");
                                    contador = 5;
                                    for (int i = 0; i < contador; i++)
                                    {
                                        Console.Write(".");
                                        Thread.Sleep(500);
                                    }
                                    Console.WriteLine(" ");
                                    Console.WriteLine($"TAREFA ATUALIZADA: {TarefaSelecionada}");
                                    Console.WriteLine(" ");
                                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
                                    Console.ReadKey();
                                    return;

                                default:
                                    Console.Clear();
                                    Console.WriteLine("Opção inválida! Informe uma opção existente.");

                                    continue;

                            }


                        }
                    }
                    else
                    {
                        Console.WriteLine(" ");
                        Console.WriteLine("Número inválido! Tente novamente.");
                    }
                }

            }

        }


    }
}

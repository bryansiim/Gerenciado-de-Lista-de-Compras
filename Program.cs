namespace ListaDeCompras;
using System.IO;

public class Program
{
    public static void Main()
    {
        // Estrutura
        string path = @"C:\Visual Studio\C#Projects\Gerenciador de Lista de Compras\";
        string fileName = "ListaDeCompras.txt";
        string filePath = path + fileName;

        List<string> shoppingList = new List<string>();

        // Lógica
        if (File.Exists(filePath))
        {
            shoppingList.AddRange(File.ReadAllLines(filePath));
        }

        while (true)
        {
            Console.WriteLine("\n======Lista de Compras======");
            Console.WriteLine("1- Adicionar item");
            Console.WriteLine("2- Remover item");
            Console.WriteLine("3- Exibir lista");
            Console.WriteLine("4- Zerar a lista");
            Console.WriteLine("5- Salvar e sair");

            string choiceUser = Console.ReadLine();

            switch (choiceUser)
            {
                case "1":
                    Console.WriteLine("Digite o item para adicionar: ");
                    string itemInsirt = Console.ReadLine();

                    if (!string.IsNullOrEmpty(itemInsirt))
                    {
                        shoppingList.Add(itemInsirt);
                        Console.WriteLine($"Item '{itemInsirt}' adicionado com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Voce deve digitar um item.");
                    }
                    break;

                case "2":

                    Console.WriteLine("Digite o nome do item que deseja remover: ");
                    string itemRemove = Console.ReadLine();

                    if (shoppingList.Remove(itemRemove))
                    {
                        Console.WriteLine($"Item '{itemRemove}' removido com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine($"Item '{itemRemove}' nao encontrado.");
                    }
                        break;

                case "3":
                    Console.WriteLine("\n Itens na sua Lista de Compras: ");

                    if (shoppingList.Count == 0)
                    {
                        Console.WriteLine("Sua lista de compras esta vazia.");
                    }
                    else
                    {
                        for (int i = 0; i < shoppingList.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}- {shoppingList[i]}");
                        }
                    }


                    break;

                case "4":

                    Console.WriteLine("Zerando a lista...");
                    shoppingList.Clear();

                    break;

                case "5":
                    File.WriteAllLines(filePath, shoppingList);
                    Console.WriteLine("Lista salva com sucesso! Saindo do programa...");
                    return;

                default:
                    Console.WriteLine("Opcao invalida. Tente novamente");
                       
                    break;

                    // Finalizado //





            }
        }
    }
}

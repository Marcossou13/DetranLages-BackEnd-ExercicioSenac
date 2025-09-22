
static class TelaInicialView
{
    public static void Exibir()
    {
        bool rep = true;
        while(rep)
        {
        Console.WriteLine("1-Exibir todas as infracoes, 2-Exibir todas as multas, 3-Exibir informaçoes de acordo com a placa do carro");
        int escolha = int.Parse(Console.ReadLine());
        switch (escolha)
        {
            case 1:
                InfracaoView.ExibirTodos();
                rep = false;
                break;
            case 2:
                MultaView.ExibirTodos();
                rep = false;
                break;
            case 3:
                VeiculoView.Exibir();
                rep = false;
                break;
            default:
                Console.WriteLine("Opção invalida");
            break;
        }
        }
    }
}
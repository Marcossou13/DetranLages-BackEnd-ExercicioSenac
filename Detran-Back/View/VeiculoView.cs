static public class VeiculoView
{
    static public void Exibir()
    {
        bool rep = true;
        while (rep == true)
        {
            Console.WriteLine("Por favor insira a placa do veiculo");
            string placa = Console.ReadLine();
            if (VeiculoController.Autenticar(placa) == true)
            {
                Veiculo veiculo = VeiculoController.Indentificar(placa);
                InfracaoView.Exibir(veiculo);
            }
            else
            {
                Console.WriteLine("Placa incorreta ou não registrada");
                Console.WriteLine("1- Tentar novamente, 2-Sair do sitema");
                int esc = int.Parse(Console.ReadLine());
                if (esc == 2)
                {
                    rep = false;
                }
            }
        }
    }
}
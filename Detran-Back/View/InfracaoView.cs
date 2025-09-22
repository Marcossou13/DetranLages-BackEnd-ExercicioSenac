static class InfracaoView
{
    static public void Exibir(Veiculo veiculo)
    {
        if (InfracaoController.AutenticarInfracaoDiferente0(veiculo))
        {
            Console.WriteLine("Infrações deste automovel:");
            foreach (Infracao inf in InfracaoController.ObterPorId(veiculo.Id))
            {
                ExibirInfracoes(inf);
            }
        }
        else
        {
            Console.WriteLine("Este automovel não possui infrações registradas");
            Console.WriteLine("");
        }
        Escolha(veiculo);
    }
    static private void ExibirInfracoes(Infracao inf)
    {
        Console.WriteLine($"Tipo: {inf.Tipo}");
        if (inf.DataHora == null)
        {
            Console.WriteLine($"Data não registrada");
        }
        else
        {
            Console.WriteLine($"Data: {inf.DataHora}");
        }
        if (inf.Local == null)
        {
            Console.WriteLine($"Local não registrado");
        }
        else
        {
            Console.WriteLine($"Local: {inf.Local}");
        }
        Console.WriteLine($"Gravidade: {InfracaoController.TransformadorGravidade(inf.Gravidade)}");
    }
    static private void Escolha(Veiculo veiculo)
    {
        Console.WriteLine("1-Adicionar Infracao e multa, 2-Editar infração e/ou multa, 3-Deletar infracao e multa, 4-Exibir multas");
        int esc = int.Parse(Console.ReadLine());
        switch(esc)
        {
        case 1:
            Console.WriteLine("Função ñ implementada");
        break;
        case 2:
            Console.WriteLine("Função ñ implementada");
        break;
        case 3:
            Console.WriteLine("Função ñ implementada");
        break;
        case 4:
        if (InfracaoController.AutenticarInfracaoDiferente0(veiculo))
        {
            Console.WriteLine("");
            Console.WriteLine("Digite o id da infração em que deseja ver suas multas");
            int i = int.Parse(Console.ReadLine());
            Infracao inf = InfracaoController.Listar(i);
            MultaView.Exibir(inf);
        }
        else
        {
            Console.WriteLine("Não ha infrações nem multas registradas deste veiculo");
        }
        break;
        }
    }
    static public void ExibirTodos()
    {
        if (InfracaoController.ObterTodos() != null && InfracaoController.ObterTodos().Count() > 0)
        {
            Console.WriteLine("Infrações:");
            foreach (Infracao inf in InfracaoController.ObterTodos())
            {
                Console.WriteLine($"Id do automovel: {inf.VeiculoID}");
                ExibirInfracoes(inf);
            }
        }
        else
        {
            Console.WriteLine("Não ha infrações registradas");
            Console.WriteLine("");
        }
    }
}
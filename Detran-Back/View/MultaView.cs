static class MultaView
{
    static public void Exibir(Infracao infracao)
    {
        if (MultaController.AutenticarMultaDiferente0(infracao))
        {
            Console.WriteLine($"Multas registradas da infração de id: {infracao.Id}");
            foreach(Multa multa in MultaController.ObterPorId(infracao.Id))
            {
                ExibirMultas(multa);
            }
        }
        else
        {
            Console.WriteLine("Nenhuma multa registrada a esta infracao");
        }
    }
    static private void ExibirMultas(Multa multa)
    {
        Console.WriteLine($"");
        Console.WriteLine($"Data da emissão: {multa.DataEmissao}");
        Console.WriteLine($"Status: {multa.Status}");
        Console.WriteLine($"Valor: {multa.Valor}");
    }
    static public void ExibirTodos()
    {
        if (MultaController.ObterTodos() != null && MultaController.ObterTodos().Count() > 0)
        {
            Console.WriteLine("Multas:");
            foreach (Multa mul in MultaController.ObterTodos())
            {
                ExibirMultas(mul);
                Console.WriteLine($"Id da infração: {mul.InfracaoId}");
            }
        }
        else
        {
            Console.WriteLine("Não ha multas registradas");
            Console.WriteLine("");
        }
    }
}
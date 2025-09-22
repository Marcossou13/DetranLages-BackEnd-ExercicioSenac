static class InfracaoController
{
    static public void Adicionar(Veiculo veiculo, string local, string tipo, int gravidade)
    {
        Infracao infracao = new Infracao();
        infracao.DataHora = DateTime.Now;
        infracao.Local = local;
        infracao.Tipo = tipo;
        infracao.Gravidade = gravidade;
        infracao.Veiculo = veiculo;
        infracao.VeiculoID = veiculo.Id;
        new InfracaoDAO().Adicionar(infracao);
    }
    static public Infracao Listar(int id)
    {
        return new InfracaoDAO().Listar(id);
    }
    static public List<Infracao> ObterPorId(int veiculoId)
    {
        return new InfracaoDAO().ListarPorId(veiculoId);
    }
    static public List<Infracao> ObterTodos()
    {
        return new InfracaoDAO().ListarTodos();
    }
    static public bool AutenticarInfracaoDiferente0(Veiculo veiculo)
    {
        if (ObterPorId(veiculo.Id) != null && ObterPorId(veiculo.Id).Count() > 0)
        {
            return true;
        }
        return false;
    }
    static public string TransformadorGravidade(int i)
    {
        switch (i)
        {
            case 1:
                return "Leve";
            case 2:
                return "Média";
            case 3:
                return "Grave";
            case 4:
                return "Gravissima";
            default:
                return "Gravidade registrada incorretamente";
        }
    }
}
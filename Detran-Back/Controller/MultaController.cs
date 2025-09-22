static class MultaController
{
    static public void Adicionar(Infracao inf, int status, double valor)
    {
        Multa multa = new Multa();
        multa.Valor = valor;
        multa.Infracao = inf;
        multa.InfracaoId = inf.Id;
        multa.Status = status;
        multa.DataEmissao = DateTime.Now;
        new MultaDAO().Adicionar(multa);
    }
    static public Multa Listar(int id)
    {
        return new MultaDAO().Listar(id);
    }
    static public List<Multa> ObterPorId(int infracaoId)
    {
        return new MultaDAO().ListarPorId(infracaoId);
    }
    static public List<Multa> ObterTodos()
    {
        return new MultaDAO().ListarTodos();
    }
    static public bool AutenticarMultaDiferente0(Infracao infracao)
    {
        if (ObterPorId(infracao.Id) != null && ObterPorId(infracao.Id).Count() > 0)
        {
            return true;
        }
        return false;
    }
}
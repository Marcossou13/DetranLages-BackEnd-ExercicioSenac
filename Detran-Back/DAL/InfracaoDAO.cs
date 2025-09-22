
class InfracaoDAO : IDAO<Infracao>
{
    DetranContext context = new DetranContext();
    public void Adicionar(Infracao obj)
    {
        throw new NotImplementedException();
    }

    public void Deletar(int id)
    {
        throw new NotImplementedException();
    }

    public void Editar(Infracao obj)
    {
        throw new NotImplementedException();
    }

    public Infracao Listar(int id)
    {
        return context.Infracoes.FirstOrDefault(e => e.Id == id);
    }
    public List<Infracao> ListarPorId(int veiculoId)
    {
        return context.Infracoes.Where(e => e.VeiculoID == veiculoId).ToList();
    }

    public List<Infracao> ListarTodos()
    {
        return context.Infracoes.ToList();
    }
}
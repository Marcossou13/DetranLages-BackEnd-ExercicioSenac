
class MultaDAO : IDAO<Multa>
{
    DetranContext context = new DetranContext();
    public void Adicionar(Multa obj)
    {
        throw new NotImplementedException();
    }

    public void Deletar(int id)
    {
        throw new NotImplementedException();
    }

    public void Editar(Multa obj)
    {
        throw new NotImplementedException();
    }

    public Multa Listar(int id)
    {
        return context.Multas.FirstOrDefault(e => e.Id == id);
    }
    public List<Multa> ListarPorId(int infracaoId)
    {
        return context.Multas.Where(e => e.InfracaoId == infracaoId).ToList();
    }

    public List<Multa> ListarTodos()
    {
        return context.Multas.ToList();
    }
}
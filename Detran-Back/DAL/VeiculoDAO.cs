
class VeiculoDAO : IDAO<Veiculo>
{
    DetranContext context = new DetranContext();
    public void Adicionar(Veiculo obj)
    {
        throw new NotImplementedException();
    }

    public void Deletar(int id)
    {
        throw new NotImplementedException();
    }

    public void Editar(Veiculo obj)
    {
        throw new NotImplementedException();
    }

    public Veiculo Listar(int id)
    {
        return context.Veiculos.FirstOrDefault(e => e.Id == id);
    }
    public List<Veiculo> ListarPorId(int proprietarioId)
    {
        return context.Veiculos.Where(e => e.ProprietarioId == proprietarioId).ToList();
    }

    public List<Veiculo> ListarTodos()
    {
        return context.Veiculos.ToList();
    }
}
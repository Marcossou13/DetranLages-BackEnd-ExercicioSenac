
class ProprietarioDAO : IDAO<Proprietario>
{
    DetranContext context = new DetranContext();
    public void Adicionar(Proprietario obj)
    {
        throw new NotImplementedException();
    }

    public void Deletar(int id)
    {
        throw new NotImplementedException();
    }

    public void Editar(Proprietario obj)
    {
        throw new NotImplementedException();
    }

    public Proprietario Listar(int id)
    {
        return context.Proprietarios.FirstOrDefault(e => e.Id == id);
    }

    public List<Proprietario> ListarTodos()
    {
        return context.Proprietarios.ToList();
    }
}
interface  IDAO <T>
{
    public void Adicionar(T obj);
    public void Editar(T obj);
    public void Deletar(int id);
    public List<T> ListarTodos();
    public T Listar (int id);
}
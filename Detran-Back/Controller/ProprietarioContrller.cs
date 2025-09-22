public static class ProprietarioController
{
    public static void Adicionar(string nome,DateTime dataNascimento,string cpf)
    {
        Proprietario prop = new Proprietario();
        prop.Nome = nome;
        prop.DataNascimento = dataNascimento;
        prop.Cpf = cpf;
        new ProprietarioDAO().Adicionar(prop);
    }
    public static Proprietario Listar(int id)
    {
        new ProprietarioDAO().Listar(id);
    }
    public static List<Proprietario> ObterTodos()
    {
        new ProprietarioDAO().ListarTodos();
    }
}
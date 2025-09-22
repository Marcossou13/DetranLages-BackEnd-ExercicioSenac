static class VeiculoController
{
    static public void Adicionar(string placa,string modelo,Proprietario prop)
    {
        Veiculo veiculo = new Veiculo();
        veiculo.Placa = placa;
        veiculo.Modelo = modelo;
        veiculo.Proprietario = prop;
        veiculo.ProprietarioId = prop.Id;
        new VeiculoDAO().Adicionar(veiculo);
    }
    static public Veiculo Listar(int id)
    {
        return new VeiculoDAO().Listar(id);
    }
    static public List<Veiculo> ObterPorID(int proprietarioId)
    {
        return new VeiculoDAO().ListarPorId(proprietarioId);
    }
    static public List<Veiculo> ObterTodos()
    {
        return new VeiculoDAO().ListarTodos();
    }
    public static bool Autenticar(string placa)
    {
        Indentificar(placa);
        if(placa != null)
        {
            return true;
        }
        return false;
    }
    static public Veiculo Indentificar(string placa)
    {
        List<Veiculo> v = ObterTodos();
        Veiculo veiculo = v.Find(a => a.Placa == placa);
        return veiculo;
    }
}
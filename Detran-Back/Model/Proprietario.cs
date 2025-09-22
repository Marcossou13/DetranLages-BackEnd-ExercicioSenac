using System.ComponentModel.DataAnnotations;
public class Proprietario
{
    [Key]
    public int Id { get; set; }
    public string Nome { get; set; }
    public DateTime DataNascimento { get; set; }
    public string Cpf { get; set; }
    public List<Veiculo> Veiculos { get; set; }
}
using System.ComponentModel.DataAnnotations;
public class Veiculo
{
    [Key]
    public int Id { get; set; }
    public string Placa { get; set; }
    public string Modelo { get; set; }
    public Proprietario Proprietario { get; set; }
    public int ProprietarioId { get; set; }
    public List<Infracao> Infracoes { get; set; } = new List<Infracao>();
}
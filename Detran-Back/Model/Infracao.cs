using System.ComponentModel.DataAnnotations;
public class Infracao
{
    [Key]
    public int Id { get; set; }
    public DateTime? DataHora { get; set; }
    public string? Local { get; set; }
    public string Tipo { get; set; }
    public int Gravidade { get; set; }
    public Veiculo Veiculo { get; set; }
    public int VeiculoID { get; set; }
    // tem que coloca um list de multas aqui
}
using System.ComponentModel.DataAnnotations;
class Multa
{
    [Key]
    public int Id { get; set; }
    public double Valor { get; set; }
    public DateTime DataEmissao { get; set; }
    public int Status { get; set; }
    public Infracao Infracao { get; set; }
    public int InfracaoId { get; set; }
}
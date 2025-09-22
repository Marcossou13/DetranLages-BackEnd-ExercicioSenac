using Microsoft.EntityFrameworkCore;
class DetranContext : DbContext
{
    string stringConexao = "Server=localhost;Port=3306;Database=DetranLages;Uid=root;Pwd=";
    public DbSet<Veiculo> Veiculos { get; set; }
    public DbSet<Proprietario> Proprietarios { get; set; }
    public DbSet<Infracao> Infracoes { get; set; }
    public DbSet<Multa> Multas { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySql(stringConexao, ServerVersion.AutoDetect(stringConexao));
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Multa>().HasKey(m => m.Id);
        builder.Entity<Infracao>().HasKey(m => m.Id);
        builder.Entity<Veiculo>().HasKey(m => m.Id);
        builder.Entity<Proprietario>().HasKey(m => m.Id);
        builder.Entity<Proprietario>().HasData(
         new Proprietario()
         {
             Id = 1,
             Nome = "Adalberson Silva Moto",
             DataNascimento = new DateTime(2001, 6, 14),
             Cpf = "455.656.465-01",
         }
        );
        builder.Entity<Veiculo>().HasData(
            new Veiculo()
            {
                Id = 1,
                Placa = "LSN4149",
                Modelo = "SUV",
                ProprietarioId = 1,
            }
        );
        builder.Entity<Infracao>().HasData(
            new Infracao()
            {
                Id = 1,
                DataHora = new DateTime(2017, 9, 22),
                Tipo = "Excesso de velocidade",
                Gravidade = 4,
                VeiculoID = 1,
            }
        );
        builder.Entity<Multa>().HasData(
            new Multa()
            {
                Id = 1,
                Valor = 880.41,
                Status = 2,
                DataEmissao = new DateTime(2017, 9, 22, 17, 34, 22),
                InfracaoId = 1,
            }
        );
    }
}

// List<Veiculo> veiculos = new List<Veiculo>();
// List<Infracao> infracoes = new List<Infracao>();
// builder.Entity<Proprietario>().HasData(
//         new Proprietario()
//         {
//             Id = 1,
//             Nome = "Adalberson Silva Moto",
//             DataNascimento = new DateTime(2001, 6, 14),
//             Cpf = "455.656.465-01",
//             Veiculos = veiculos,
//         }
// );
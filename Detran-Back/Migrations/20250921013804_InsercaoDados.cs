using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Detran_Back.Migrations
{
    /// <inheritdoc />
    public partial class InsercaoDados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "placa",
                table: "Veiculos",
                newName: "Placa");

            migrationBuilder.RenameColumn(
                name: "modelo",
                table: "Veiculos",
                newName: "Modelo");

            migrationBuilder.InsertData(
                table: "Proprietarios",
                columns: new[] { "Id", "Cpf", "DataNascimento", "Nome" },
                values: new object[] { 1, "455.656.465-01", new DateTime(2001, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adalberson Silva Moto" });

            migrationBuilder.InsertData(
                table: "Veiculos",
                columns: new[] { "Id", "Modelo", "Placa", "ProprietarioId" },
                values: new object[] { 1, "SUV", "LSN4149", 1 });

            migrationBuilder.InsertData(
                table: "Infracoes",
                columns: new[] { "Id", "DataHora", "Gravidade", "Local", "Tipo", "VeiculoID" },
                values: new object[] { 1, new DateTime(2017, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, "Excesso de velocidade", 1 });

            migrationBuilder.InsertData(
                table: "Multas",
                columns: new[] { "Id", "DataEmissao", "InfracaoId", "Status", "Valor" },
                values: new object[] { 1, new DateTime(2017, 9, 22, 17, 34, 22, 0, DateTimeKind.Unspecified), 1, 2, 880.40999999999997 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Multas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Infracoes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Veiculos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Proprietarios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.RenameColumn(
                name: "Placa",
                table: "Veiculos",
                newName: "placa");

            migrationBuilder.RenameColumn(
                name: "Modelo",
                table: "Veiculos",
                newName: "modelo");
        }
    }
}

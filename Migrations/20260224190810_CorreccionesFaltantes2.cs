using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _02_razor.Migrations
{
    /// <inheritdoc />
    public partial class CorreccionesFaltantes2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
            name: "Estado",
            table: "Personas",
            type: "nvarchar(2)",
            maxLength: 2,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");
            /* migrationBuilder.UpdateData(
     table: "Personas",
     keyColumn: "ID",
     keyValue: 5, // Asegúrate de que este sea el ID correcto que deseas actualizar
     column: "Genero",
     value: 0);

            /* Miguel Eduardo Urena Nieto */
            migrationBuilder.Sql("UPDATE Personas SET Genero = 0 WHERE Genero = 72");
            migrationBuilder.Sql("UPDATE Personas SET RFC10 = 'XXXX000000' WHERE RFC10 = '1' OR RFC10 IS NULL OR RFC10 = ''");
            migrationBuilder.Sql("UPDATE Personas SET RFCHomoClave = 'XXX' WHERE RFCHomoClave IS NULL OR RFCHomoClave = ''");
            migrationBuilder.Sql("UPDATE Personas SET CURP = 'XXXX000000XXXXXX00' WHERE CURP IS NULL OR CURP = ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_Diseño.Migrations
{
    public partial class AgregarImagenProducto : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenUrl",
                table: "Productos",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagesUrl",
                table: "Productos",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenUrl",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "ImagesUrl",
                table: "Productos");
        }
    }
}

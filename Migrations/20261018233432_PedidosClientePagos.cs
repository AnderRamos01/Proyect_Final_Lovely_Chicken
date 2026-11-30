using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_Diseño.Migrations
{
    /// <inheritdoc />
    public partial class PedidosClientePagos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EstadoPago",
                table: "Pedidos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "PENDIENTE");

            migrationBuilder.AddColumn<string>(
                name: "MedioPagoSolicitado",
                table: "Pedidos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "EFECTIVO");

            migrationBuilder.AddColumn<string>(
                name: "ReferenciaEntrega",
                table: "Pedidos",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenciaPago",
                table: "Pedidos",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelefonoContacto",
                table: "Pedidos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenConfirmacion",
                table: "Pedidos",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Version",
                table: "Pedidos",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            // Conservar el estado de los pedidos que ya tenían una venta registrada.
            migrationBuilder.Sql(@"UPDATE p SET p.EstadoPago = N'PAGADO',
                p.MedioPagoSolicitado = v.MedioPago
                FROM Pedidos p INNER JOIN Ventas v ON v.IdPedido = p.IdPedido;");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_TokenConfirmacion",
                table: "Pedidos",
                column: "TokenConfirmacion",
                unique: true,
                filter: "[TokenConfirmacion] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pedidos_TokenConfirmacion",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "EstadoPago",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "MedioPagoSolicitado",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "ReferenciaEntrega",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "ReferenciaPago",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "TelefonoContacto",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "TokenConfirmacion",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "Pedidos");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ControleGastos.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageTextAndMediaRef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MediaRef",
                table: "InboundMessages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Text",
                table: "InboundMessages",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MediaRef",
                table: "InboundMessages");

            migrationBuilder.DropColumn(
                name: "Text",
                table: "InboundMessages");
        }
    }
}

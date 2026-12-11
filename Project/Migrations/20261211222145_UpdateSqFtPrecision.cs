using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FieldOps.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSqFtPrecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "SquareFootage",
                table: "quotes",
                type: "decimal(10,2)",
                maxLength: 100,
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldMaxLength: 100);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "SquareFootage",
                table: "quotes",
                type: "decimal(65,30)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldMaxLength: 100,
                oldPrecision: 10,
                oldScale: 2);
        }
    }
}

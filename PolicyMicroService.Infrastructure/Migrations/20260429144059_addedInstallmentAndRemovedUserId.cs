using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PolicyMicroService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addedInstallmentAndRemovedUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumberOfInstallments",
                table: "Policies",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberOfInstallments",
                table: "Policies");
        }
    }
}

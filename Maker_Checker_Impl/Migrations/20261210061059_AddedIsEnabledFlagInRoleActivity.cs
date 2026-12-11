using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maker_Checker_Impl.Migrations
{
    /// <inheritdoc />
    public partial class AddedIsEnabledFlagInRoleActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "RoleActivities",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "RoleActivities");
        }
    }
}

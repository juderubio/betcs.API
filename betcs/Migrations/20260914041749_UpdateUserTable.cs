using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace betcs.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "tbl_users");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "tbl_users",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "tbl_users",
                newName: "DateModified");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tbl_users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                table: "tbl_users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_users",
                table: "tbl_users",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_users",
                table: "tbl_users");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tbl_users");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                table: "tbl_users");

            migrationBuilder.RenameTable(
                name: "tbl_users",
                newName: "Users");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Users",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "DateModified",
                table: "Users",
                newName: "CreatedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");
        }
    }
}

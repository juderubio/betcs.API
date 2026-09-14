using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace betcs.Migrations
{
    /// <inheritdoc />
    public partial class AddRolesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Create roles table
            migrationBuilder.CreateTable(
                name: "tbl_roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    RoleName = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    IsActive = table.Column<bool>(
                        type: "bit",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_roles", x => x.RoleId);
                });

            // 2. Insert initial roles
            migrationBuilder.InsertData(
                table: "tbl_roles",
                columns: new[] { "RoleId", "RoleName", "IsActive" },
                values: new object[,]
                {
            { 1, "Admin", true },
            { 2, "Staff", true },
            { 3, "Speaker", true }
                });

            // 3. Add RoleId as nullable first
            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "tbl_users",
                type: "int",
                nullable: true);

            // 4. Convert the existing text Role into RoleId
            migrationBuilder.Sql(@"
        UPDATE u
        SET u.RoleId = r.RoleId
        FROM tbl_users u
        INNER JOIN tbl_roles r
            ON u.Role = r.RoleName;
    ");

            // 5. Make RoleId required
            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "tbl_users",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            // 6. We no longer need the old Role string column
            migrationBuilder.DropColumn(
                name: "Role",
                table: "tbl_users");

            // 7. Index RoleId
            migrationBuilder.CreateIndex(
                name: "IX_tbl_users_RoleId",
                table: "tbl_users",
                column: "RoleId");

            // 8. Create foreign key
            migrationBuilder.AddForeignKey(
                name: "FK_tbl_users_tbl_roles_RoleId",
                table: "tbl_users",
                column: "RoleId",
                principalTable: "tbl_roles",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_users_tbl_roles_RoleId",
                table: "tbl_users");

            migrationBuilder.DropTable(
                name: "tbl_roles");

            migrationBuilder.DropIndex(
                name: "IX_tbl_users_RoleId",
                table: "tbl_users");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "tbl_users");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "tbl_users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}

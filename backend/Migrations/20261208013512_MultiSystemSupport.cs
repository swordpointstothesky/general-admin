using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeneralAdmin.Backend.Migrations
{
    /// <inheritdoc />
    public partial class MultiSystemSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "Teachers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "Roles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "Permissions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "OperationLogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "Menus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemId",
                table: "DictTypes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppSystems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HomePath = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSystems", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Roles_SystemId",
                table: "Roles",
                column: "SystemId");

            migrationBuilder.CreateIndex(
                name: "IX_Menus_SystemId",
                table: "Menus",
                column: "SystemId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSystems_Code",
                table: "AppSystems",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_AppSystems_SystemId",
                table: "Menus",
                column: "SystemId",
                principalTable: "AppSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_AppSystems_SystemId",
                table: "Roles",
                column: "SystemId",
                principalTable: "AppSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Menus_AppSystems_SystemId",
                table: "Menus");

            migrationBuilder.DropForeignKey(
                name: "FK_Roles_AppSystems_SystemId",
                table: "Roles");

            migrationBuilder.DropTable(
                name: "AppSystems");

            migrationBuilder.DropIndex(
                name: "IX_Roles_SystemId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Menus_SystemId",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "Permissions");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "OperationLogs");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "SystemId",
                table: "DictTypes");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebPortal.Migrations
{
    /// <inheritdoc />
    public partial class InitMsSql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fix string column types
            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Warriors",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Warriors",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Warriors",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            // ----- PRIMARY KEY FIX -----

            // 1. Drop primary key
            migrationBuilder.DropPrimaryKey(
                name: "PK_Warriors",
                table: "Warriors");

            // 2. Drop Id column
            migrationBuilder.DropColumn(
                name: "Id",
                table: "Warriors");

            // 3. Recreate Id column with IDENTITY
            migrationBuilder.AddColumn<int>(
                    name: "Id",
                    table: "Warriors",
                    nullable: false,
                    defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            // 4. Re-add primary key
            migrationBuilder.AddPrimaryKey(
                name: "PK_Warriors",
                table: "Warriors",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1. Drop primary key
            migrationBuilder.DropPrimaryKey(
                name: "PK_Warriors",
                table: "Warriors");

            // 2. Drop Id column
            migrationBuilder.DropColumn(
                name: "Id",
                table: "Warriors");

            // 3. Recreate Id column for SQLite
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Warriors",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            // 4. Re-add primary key
            migrationBuilder.AddPrimaryKey(
                name: "PK_Warriors",
                table: "Warriors",
                column: "Id");

            // Restore text columns
            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Warriors",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Warriors",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Warriors",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}

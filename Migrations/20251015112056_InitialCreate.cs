using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Migrations;
using Centea_Laura_Labb2.Models;
using Microsoft.EntityFrameworkCore;

/* namespace Centea_Laura_Labb2.Data
{
    public class Centea_Laura_Labb2Context : DbContext
    {
        public Centea_Laura_Labb2Context (DbContextOptions<Centea_Laura_Labb2Context> options)
            : base(options)
        {
        }

        public DbSet<Centea_Laura_Labb2.Models.Books> Books { get; set; } = default!;
    }
} */

#nullable disable

namespace Centea_Laura_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Book",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Book");
        }
    }
}

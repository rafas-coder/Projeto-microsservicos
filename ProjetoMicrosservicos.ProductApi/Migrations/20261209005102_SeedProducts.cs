using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoMicrosservicos.ProductApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Insert into products(Name, Price, Description, Stock, Image_URL, Category_Id) " +
                "values ('Caderno', 7.55, 'Caderno Espiral', 10, 'caderno1.jpg', 1)");
            migrationBuilder.Sql("Insert into products(Name, Price, Description, Stock, Image_URL, Category_Id) " +
                "values ('Lápis', 3.45, 'Lápis Preto', 20, 'lapis1.jpg', 1)");
            migrationBuilder.Sql("Insert into products(Name, Price, Description, Stock, Image_URL, Category_Id) " +
                "values ('Clips', 5.33, 'Clips para papel', 50, 'clips1.jpg', 2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete from products where Name in ('Caderno', 'Lápis', 'Clips')");
        }
    }
}

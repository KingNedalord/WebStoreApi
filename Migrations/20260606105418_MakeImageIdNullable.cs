using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class MakeImageIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_images_image_id",
                table: "products");

            migrationBuilder.AlterColumn<Guid>(
                name: "image_id",
                table: "products",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "fk_products_images_image_id",
                table: "products",
                column: "image_id",
                principalTable: "images",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_images_image_id",
                table: "products");

            migrationBuilder.AlterColumn<Guid>(
                name: "image_id",
                table: "products",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_products_images_image_id",
                table: "products",
                column: "image_id",
                principalTable: "images",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

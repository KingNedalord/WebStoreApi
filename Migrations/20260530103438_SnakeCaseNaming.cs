using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class SnakeCaseNaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_Addresses_AddressId",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Images_ImageId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Suppliers_SupplierId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_Addresses_AddressId",
                table: "Suppliers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Suppliers",
                table: "Suppliers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Products",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Images",
                table: "Images");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Addresses",
                table: "Addresses");

            migrationBuilder.RenameTable(
                name: "Suppliers",
                newName: "suppliers");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "products");

            migrationBuilder.RenameTable(
                name: "Images",
                newName: "images");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "clients");

            migrationBuilder.RenameTable(
                name: "Addresses",
                newName: "addresses");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "suppliers",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "suppliers",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "suppliers",
                newName: "phone_number");

            migrationBuilder.RenameColumn(
                name: "AddressId",
                table: "suppliers",
                newName: "address_id");

            migrationBuilder.RenameIndex(
                name: "IX_Suppliers_AddressId",
                table: "suppliers",
                newName: "ix_suppliers_address_id");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "products",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "products",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "products",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "products",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "products",
                newName: "supplier_id");

            migrationBuilder.RenameColumn(
                name: "LastUpdateDate",
                table: "products",
                newName: "last_update_date");

            migrationBuilder.RenameColumn(
                name: "ImageId",
                table: "products",
                newName: "image_id");

            migrationBuilder.RenameColumn(
                name: "AvailableStock",
                table: "products",
                newName: "available_stock");

            migrationBuilder.RenameIndex(
                name: "IX_Products_SupplierId",
                table: "products",
                newName: "ix_products_supplier_id");

            migrationBuilder.RenameIndex(
                name: "IX_Products_ImageId",
                table: "products",
                newName: "ix_products_image_id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "images",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ImageData",
                table: "images",
                newName: "image_data");

            migrationBuilder.RenameColumn(
                name: "Lastname",
                table: "clients",
                newName: "lastname");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "clients",
                newName: "gender");

            migrationBuilder.RenameColumn(
                name: "Firstname",
                table: "clients",
                newName: "firstname");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "clients",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RegisterDate",
                table: "clients",
                newName: "register_date");

            migrationBuilder.RenameColumn(
                name: "BirthDay",
                table: "clients",
                newName: "birth_day");

            migrationBuilder.RenameColumn(
                name: "AddressId",
                table: "clients",
                newName: "address_id");

            migrationBuilder.RenameIndex(
                name: "IX_Clients_AddressId",
                table: "clients",
                newName: "ix_clients_address_id");

            migrationBuilder.RenameColumn(
                name: "Street",
                table: "addresses",
                newName: "street");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "addresses",
                newName: "country");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "addresses",
                newName: "city");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "addresses",
                newName: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_suppliers",
                table: "suppliers",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_products",
                table: "products",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_images",
                table: "images",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_clients",
                table: "clients",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_addresses",
                table: "addresses",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_clients_addresses_address_id",
                table: "clients",
                column: "address_id",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_products_images_image_id",
                table: "products",
                column: "image_id",
                principalTable: "images",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_products_suppliers_supplier_id",
                table: "products",
                column: "supplier_id",
                principalTable: "suppliers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_suppliers_addresses_address_id",
                table: "suppliers",
                column: "address_id",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clients_addresses_address_id",
                table: "clients");

            migrationBuilder.DropForeignKey(
                name: "fk_products_images_image_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_products_suppliers_supplier_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_suppliers_addresses_address_id",
                table: "suppliers");

            migrationBuilder.DropPrimaryKey(
                name: "pk_suppliers",
                table: "suppliers");

            migrationBuilder.DropPrimaryKey(
                name: "pk_products",
                table: "products");

            migrationBuilder.DropPrimaryKey(
                name: "pk_images",
                table: "images");

            migrationBuilder.DropPrimaryKey(
                name: "pk_clients",
                table: "clients");

            migrationBuilder.DropPrimaryKey(
                name: "pk_addresses",
                table: "addresses");

            migrationBuilder.RenameTable(
                name: "suppliers",
                newName: "Suppliers");

            migrationBuilder.RenameTable(
                name: "products",
                newName: "Products");

            migrationBuilder.RenameTable(
                name: "images",
                newName: "Images");

            migrationBuilder.RenameTable(
                name: "clients",
                newName: "Clients");

            migrationBuilder.RenameTable(
                name: "addresses",
                newName: "Addresses");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Suppliers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Suppliers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "phone_number",
                table: "Suppliers",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "address_id",
                table: "Suppliers",
                newName: "AddressId");

            migrationBuilder.RenameIndex(
                name: "ix_suppliers_address_id",
                table: "Suppliers",
                newName: "IX_Suppliers_AddressId");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Products",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Products",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "category",
                table: "Products",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Products",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "supplier_id",
                table: "Products",
                newName: "SupplierId");

            migrationBuilder.RenameColumn(
                name: "last_update_date",
                table: "Products",
                newName: "LastUpdateDate");

            migrationBuilder.RenameColumn(
                name: "image_id",
                table: "Products",
                newName: "ImageId");

            migrationBuilder.RenameColumn(
                name: "available_stock",
                table: "Products",
                newName: "AvailableStock");

            migrationBuilder.RenameIndex(
                name: "ix_products_supplier_id",
                table: "Products",
                newName: "IX_Products_SupplierId");

            migrationBuilder.RenameIndex(
                name: "ix_products_image_id",
                table: "Products",
                newName: "IX_Products_ImageId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Images",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "image_data",
                table: "Images",
                newName: "ImageData");

            migrationBuilder.RenameColumn(
                name: "lastname",
                table: "Clients",
                newName: "Lastname");

            migrationBuilder.RenameColumn(
                name: "gender",
                table: "Clients",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "firstname",
                table: "Clients",
                newName: "Firstname");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Clients",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "register_date",
                table: "Clients",
                newName: "RegisterDate");

            migrationBuilder.RenameColumn(
                name: "birth_day",
                table: "Clients",
                newName: "BirthDay");

            migrationBuilder.RenameColumn(
                name: "address_id",
                table: "Clients",
                newName: "AddressId");

            migrationBuilder.RenameIndex(
                name: "ix_clients_address_id",
                table: "Clients",
                newName: "IX_Clients_AddressId");

            migrationBuilder.RenameColumn(
                name: "street",
                table: "Addresses",
                newName: "Street");

            migrationBuilder.RenameColumn(
                name: "country",
                table: "Addresses",
                newName: "Country");

            migrationBuilder.RenameColumn(
                name: "city",
                table: "Addresses",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Addresses",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Suppliers",
                table: "Suppliers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Products",
                table: "Products",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Images",
                table: "Images",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Addresses",
                table: "Addresses",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_Addresses_AddressId",
                table: "Clients",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Images_ImageId",
                table: "Products",
                column: "ImageId",
                principalTable: "Images",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Suppliers_SupplierId",
                table: "Products",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_Addresses_AddressId",
                table: "Suppliers",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

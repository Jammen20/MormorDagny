using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Client.Data.Migrations
{
    public partial class NormalizeAddresses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Ta bort den gamla relationen mellan Ingredients och Suppliers
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredients_Suppliers_SupplierId",
                table: "Ingredients");

            // 2. Skapa den nya Addresses-tabellen
            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    Id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    Street = table.Column<string>(
                        type: "text",
                        nullable: false),

                    PostalCode = table.Column<string>(
                        type: "text",
                        nullable: false),

                    City = table.Column<string>(
                        type: "text",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.Id);
                });

            // 3. Lägg till AddressId tillfälligt som nullable
            migrationBuilder.AddColumn<Guid>(
                name: "AddressId",
                table: "Suppliers",
                type: "uuid",
                nullable: true);

            // 4. Flytta adresserna och koppla dem till rätt leverantör
            migrationBuilder.Sql("""
                CREATE EXTENSION IF NOT EXISTS pgcrypto;

                CREATE TEMP TABLE supplier_address_map AS
                SELECT
                    "Id" AS "SupplierId",
                    gen_random_uuid() AS "AddressId",
                    TRIM(SPLIT_PART("Address", ',', 1)) AS "Street",
                    TRIM(SPLIT_PART("Address", ',', 2)) AS "City"
                FROM "Suppliers";

                INSERT INTO "Addresses" ("Id", "Street", "PostalCode", "City")
                SELECT
                    "AddressId",
                    "Street",
                    '',
                    "City"
                FROM supplier_address_map;

                UPDATE "Suppliers" s
                SET "AddressId" = m."AddressId"
                FROM supplier_address_map m
                WHERE s."Id" = m."SupplierId";

                DROP TABLE supplier_address_map;
            """);

            // 5. Gör AddressId obligatoriskt
            migrationBuilder.AlterColumn<Guid>(
                name: "AddressId",
                table: "Suppliers",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // 6. Ta bort den gamla adresskolumnen
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Suppliers");

            // 7. Gör SupplierId nullable i Ingredients
            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierId",
                table: "Ingredients",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            // 8. Skapa index för AddressId
            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_AddressId",
                table: "Suppliers",
                column: "AddressId");

            // 9. Återskapa relationen Ingredients -> Suppliers
            migrationBuilder.AddForeignKey(
                name: "FK_Ingredients_Suppliers_SupplierId",
                table: "Ingredients",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            // 10. Skapa relationen Suppliers -> Addresses
            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_Addresses_AddressId",
                table: "Suppliers",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1. Ta bort foreign keys
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredients_Suppliers_SupplierId",
                table: "Ingredients");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_Addresses_AddressId",
                table: "Suppliers");

            // 2. Återskapa gamla adresskolumnen
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Suppliers",
                type: "text",
                nullable: false,
                defaultValue: "");

            // 3. Flytta tillbaka adresserna
            migrationBuilder.Sql("""
                UPDATE "Suppliers" s
                SET "Address" =
                    CASE
                        WHEN a."City" = '' THEN a."Street"
                        ELSE a."Street" || ', ' || a."City"
                    END
                FROM "Addresses" a
                WHERE s."AddressId" = a."Id";
            """);

            // 4. Ta bort indexet
            migrationBuilder.DropIndex(
                name: "IX_Suppliers_AddressId",
                table: "Suppliers");

            // 5. Ta bort AddressId
            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "Suppliers");

            // 6. Ta bort Addresses-tabellen
            migrationBuilder.DropTable(
                name: "Addresses");

            // 7. Återställ SupplierId till obligatoriskt
            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierId",
                table: "Ingredients",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // 8. Återskapa gamla relationen
            migrationBuilder.AddForeignKey(
                name: "FK_Ingredients_Suppliers_SupplierId",
                table: "Ingredients",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
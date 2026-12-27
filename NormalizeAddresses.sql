START TRANSACTION;
ALTER TABLE "Ingredients" DROP CONSTRAINT "FK_Ingredients_Suppliers_SupplierId";

CREATE TABLE "Addresses" (
    "Id" uuid NOT NULL,
    "Street" text NOT NULL,
    "PostalCode" text NOT NULL,
    "City" text NOT NULL,
    CONSTRAINT "PK_Addresses" PRIMARY KEY ("Id")
);

ALTER TABLE "Suppliers" ADD "AddressId" uuid;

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

ALTER TABLE "Suppliers" ALTER COLUMN "AddressId" SET NOT NULL;

ALTER TABLE "Suppliers" DROP COLUMN "Address";

ALTER TABLE "Ingredients" ALTER COLUMN "SupplierId" DROP NOT NULL;

CREATE INDEX "IX_Suppliers_AddressId" ON "Suppliers" ("AddressId");

ALTER TABLE "Ingredients" ADD CONSTRAINT "FK_Ingredients_Suppliers_SupplierId" FOREIGN KEY ("SupplierId") REFERENCES "Suppliers" ("Id") ON DELETE SET NULL;

ALTER TABLE "Suppliers" ADD CONSTRAINT "FK_Suppliers_Addresses_AddressId" FOREIGN KEY ("AddressId") REFERENCES "Addresses" ("Id") ON DELETE CASCADE;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261226124335_NormalizeAddresses', '10.0.14');

COMMIT;


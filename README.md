# MormorDagny

En Avalonia-applikation för hantering av leverantörer och råvaror.

## Funktioner
- Lista leverantörer
- Lägga till leverantörer
- Ta bort leverantörer
- Lista råvaror och deras leverantörer
- Lägga till råvaror
- Uppdatera råvarors pris
- Uppdatera råvarors leverantör

## Databas

Applikationen använder PostgreSQL via Entity Framework Core.

Migrationerna skapar tabellerna och relationerna.

Om en leverantör tas bort sätts råvarans SupplierId till NULL.
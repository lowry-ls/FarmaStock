# FarmaStock

Requisitos: SDK de .NET 10 y PostgreSQL en ejecución.

Desde la carpeta del archivo .csproj (cambia las claves):

    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=FarmaciaInventarioDb;Username=postgres;Password=TU_CLAVE_POSTGRES"
    dotnet user-secrets set "Admin:Email" "admin@farmastock.com"
    dotnet user-secrets set "Admin:Password" "Cambia-Esta-Clave1"
    dotnet run --launch-profile http

Abrir http://localhost:5180. La base de datos y las tablas se crean solas.

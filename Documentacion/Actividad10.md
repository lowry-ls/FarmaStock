# Actividad 10: Identity, roles y autorización

## 1. Preparar y ejecutar (desde la carpeta del .csproj)

    dotnet tool install --global dotnet-ef      # solo si no lo tienes (si es antiguo: dotnet tool update)
    dotnet restore
    dotnet build
    dotnet user-secrets init
    dotnet user-secrets set "Admin:Email" "admin@farmastock.com"
    dotnet user-secrets set "Admin:Password" "ELIGE_UNA_CLAVE"   # 8+, mayúscula, minúscula, número y símbolo
    dotnet ef migrations add AgregarIdentity
    dotnet ef database update
    dotnet run --launch-profile https

Antes de `database update`, revisa que la migración nueva solo cree las tablas AspNet*.

## 2. Permisos

| Función | Anónimo | Usuario | Admin |
|---|---|---|---|
| Registro e inicio de sesión | Sí | Sí | Sí |
| Panel, listados, detalles, lotes, reportes, promociones | No | Sí | Sí |
| Crear, editar y eliminar; compras y movimientos nuevos | No | No | Sí |

## 3. Pruebas y capturas

1. Anónimo: abrir /Categorias y comprobar que redirige a /Account/Login.
2. Usuario: registrarse (recibe el rol "Usuario"), abrir /Categorias (sin botones) y luego /Categorias/Create (Acceso denegado).
3. Admin: iniciar sesión, abrir /Categorias (con botones Editar y Eliminar).
4. Base de datos, en pgAdmin: SELECT * FROM "AspNetRoles";
5. Program.cs: captura de UseRouting, UseAuthentication y UseAuthorization.

## 4. Commit

    git add .
    git commit -m "security: implementacion de identity, roles y autorizacion"
    git push

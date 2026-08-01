# Sistema de inventarios

Solución en .NET 8 compuesta por una API REST y una aplicación ASP.NET Core MVC.

## Proyectos

- **InventoryAPI**: administra productos, stock y órdenes mediante Entity Framework Core y SQL Server.
- **InventoryMVC**: interfaz web que consume los endpoints REST de InventoryAPI mediante HttpClient.

## Funcionalidades de la interfaz

- Resumen de productos, existencias y órdenes.
- Listado, búsqueda, detalle, creación y modificación de productos.
- Suma y resta de stock.
- Verificación de disponibilidad para una cantidad solicitada.
- Listado y detalle de órdenes.
- Creación de órdenes con múltiples productos.
- Cancelación de órdenes y presentación de mensajes de validación o error.
- Diseño adaptable para escritorio, tableta y teléfono.

## Configuración inicial

1. Configure **DefaultConnection** en **appsettings.json** de InventoryAPI para apuntar a una instancia de SQL Server.
2. Aplique las migraciones existentes:

   ~~~powershell
   dotnet ef database update --project InventoryAPI.csproj
   ~~~

3. Si cambia el puerto de la API, actualice **InventoryApi:BaseUrl** en **InventoryMVC/appsettings.json**.

No guarde usuarios, contraseñas ni otros secretos directamente en los archivos de configuración versionados. Para valores locales puede utilizar User Secrets o variables de entorno.

## Ejecución

Abra dos terminales desde la raíz de la solución.

Primero inicie la API:

~~~powershell
dotnet run --project InventoryAPI.csproj --launch-profile https
~~~

Luego inicie la aplicación MVC:

~~~powershell
dotnet run --project InventoryMVC/InventoryMVC.csproj --launch-profile https
~~~

Direcciones predeterminadas:

- Swagger de la API: **https://localhost:7009/swagger**
- Aplicación MVC: **https://localhost:7010**

Si HTTPS local no está configurado, confíe el certificado de desarrollo con:

~~~powershell
dotnet dev-certs https --trust
~~~

## Validación

Para compilar toda la solución:

~~~powershell
dotnet build InventoryAPI.slnx
~~~

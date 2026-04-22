# MiPrimerAPI

Proyecto realizado siguiendo el taller **"Creación y Consumo de APIs con ASP.NET Core"**. Incluye:

- API RESTful propia con `ProductController`
- Estructura organizada por carpetas (`Controllers`, `DTOs`, `Models`, `Repositories`, `Services`, `Data`)
- Conexión a SQL Server con Entity Framework Core
- Consumo de API externa desde `https://reqres.in/api/users`
- Archivo `.http` para pruebas rápidas

## Requisitos

- Visual Studio 2022 o superior
- .NET 8 SDK
- SQL Server LocalDB (o cambiar la cadena de conexión)

## Paso a paso para ejecutarlo

### 1) Abrir el proyecto
Abre la carpeta o el archivo `MiPrimerAPI.csproj` en Visual Studio.

### 2) Restaurar paquetes
Visual Studio normalmente los restaura solo. Si no:

```bash
dotnet restore
```

### 3) Crear la migración
En la consola del Administrador de paquetes o en terminal:

```powershell
Add-Migration InitialCreate
Update-Database
```

O con CLI:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4) Ejecutar el proyecto
Presiona `F5` o usa:

```bash
dotnet run
```

### 5) Probar endpoints
Swagger debe abrir automáticamente en:

```text
http://localhost:5000/swagger
```

Endpoints principales:

- `GET /api/product`
- `GET /api/product/{id}`
- `POST /api/product`
- `GET /api/external/users`

### 6) JSON para probar POST

```json
{
  "name": "Mouse Gamer",
  "price": 45.50
}
```

## Estructura del proyecto

```text
MiPrimerAPI/
├── Controllers/
├── DTOs/
├── Models/
├── Repositories/
├── Services/
├── Data/
├── Properties/
├── Program.cs
├── appsettings.json
└── MiPrimerAPI.csproj
```

## Subir a repositorio público

```bash
git init
git add .
git commit -m "Proyecto API ASP.NET Core"
git branch -M main
git remote add origin TU_URL_DEL_REPOSITORIO
git push -u origin main
```

## Nota importante
Este entorno no tenía .NET instalado, así que el proyecto fue preparado de forma manual y no se pudo compilar aquí. Aun así, la estructura y el código están listos para abrirse en Visual Studio, ejecutar migraciones y subirlo a GitHub.

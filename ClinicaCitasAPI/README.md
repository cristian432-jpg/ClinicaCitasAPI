# API de Gestión de Citas Médicas

Proyecto académico de Desarrollo de Servicios Web. Permite registrar, consultar, actualizar y eliminar citas médicas mediante una API REST desarrollada en C# y ASP.NET Core 8.

## Requisitos
- .NET 8 SDK
- Visual Studio 2022 o Visual Studio Code
- Postman (para probar los endpoints)

## Ejecutar el proyecto
1. Abrir una terminal en la carpeta `ClinicaCitasAPI`.
2. Ejecutar: `dotnet restore`
3. Ejecutar: `dotnet run`
4. Revisar la dirección que aparece en la terminal. En desarrollo, Swagger se habilita en `/swagger` cuando el entorno es Development.

También se puede ejecutar con `dotnet run --urls http://localhost:5000` y probar en `http://localhost:5000`.

## Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/api/citas` | Lista todas las citas |
| GET | `/api/citas/{id}` | Busca una cita por ID |
| POST | `/api/citas` | Registra una cita |
| PUT | `/api/citas/{id}` | Actualiza una cita |
| DELETE | `/api/citas/{id}` | Elimina una cita |

## Ejemplo para POST y PUT
```json
{
  "pacienteId": 1,
  "pacienteNombre": "Ana Torres",
  "medicoId": 1,
  "medicoNombre": "Dr. Luis Ramos",
  "fechaHora": "2026-12-01T10:30:00",
  "motivo": "Consulta general"
}
```

## Organización
- `Models`: clases Cita, Paciente y Medico.
- `DTOs`: estructura y validación de datos recibidos.
- `Controllers`: recibe las solicitudes HTTP.
- `Services`: contiene la lógica del CRUD y usa una lista en memoria.
- `Middleware`: captura errores no controlados y devuelve una respuesta uniforme.

## Consideración
Los datos se guardan en una lista en memoria. Por eso, al detener la aplicación, las citas registradas se pierden. No se utiliza una base de datos, tal como solicita la rúbrica.

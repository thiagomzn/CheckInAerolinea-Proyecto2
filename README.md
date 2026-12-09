# CheckIn Aerolínea

Sistema de check-in de pasajeros con dos proyectos:

- **CheckInAPI**: API REST en ASP.NET Core que aplica las reglas de negocio y persiste en SQLite.
- **CheckInWeb**: interfaz web en Blazor Server que consume la API.

Permite registrar pasajeros, asignarles un pasaje y administrar sus equipajes según el tipo de vuelo y la tarifa.

## Tecnologías

- .NET 10 (`net10.0`)
- ASP.NET Core Web API
- Entity Framework Core + SQLite
- Blazor Server (Interactive Server)
- OpenAPI (solo el documento JSON en desarrollo)

## Requisitos

- .NET SDK 10
- Visual Studio con soporte para .NET 10 (opcional)
- No hace falta SQL Server, Node ni npm: SQLite es un archivo local.

## Inicio rápido

### Opción 1: Visual Studio

1. Abrir `CheckinAerolinea.slnx`.
2. Verificar que `CheckInAPI` y `CheckInWeb` estén configurados como proyectos de inicio. El archivo `CheckInAerolinea.slnLaunch.user` ya trae un perfil llamado `New Profile` con ambos en `Start`. Si no aparece, usar **clic derecho en la solución → Configure Startup Projects → Multiple startup projects**.
3. Presionar **F5**.

La API queda en `http://localhost:5008` y la web en `http://localhost:5200`. La web abre el navegador automáticamente.

> La API debe estar corriendo antes de usar la web. Si la web muestra "No se pudo conectar con el servidor", revisar que la API esté levantada.

### Opción 2: línea de comandos

Abrir dos terminales en la raíz del proyecto.

**Terminal 1 — API:**

```powershell
dotnet run --project CheckInAPI\CheckInAerolinea.csproj --launch-profile http
```

**Terminal 2 — Web:**

```powershell
dotnet run --project CheckInWeb\CheckInWeb.csproj --launch-profile http
```

Luego abrir `http://localhost:5200`.

### Compilar toda la solución

```powershell
dotnet build CheckinAerolinea.slnx
```

## Puertos y configuración

| Qué | Valor por defecto | Dónde se configura |
|---|---|---|
| API | `http://localhost:5008` | `CheckInAPI/Properties/launchSettings.json` |
| Web | `http://localhost:5200` | `CheckInWeb/Properties/launchSettings.json` |
| URL de la API que usa la web | `http://localhost:5008` | `CheckInWeb/appsettings.Development.json` → `Api:BaseUrl` |
| Base de datos | `CheckInAPI/checkin.db` | `CheckInAPI/appsettings.json` → `ConnectionStrings:CheckInDb` |

Notas:

- Si se cambia el puerto de la API, hay que actualizar también `Api:BaseUrl` en la web.
- En producción (`CheckInWeb/appsettings.json`) `Api:BaseUrl` está vacío. Hay que definir la variable de entorno `Api__BaseUrl`; si falta o no es una URL válida, la web no arranca (`ApiOptions` se valida al inicio).
- En desarrollo la API se publica solo por HTTP. `UseHttpsRedirection` está deshabilitado para evitar el aviso de puerto HTTPS no configurado.
- La web no necesita CORS: Blazor Server ejecuta las llamadas HTTP en el servidor, no desde el navegador.

## Estructura del proyecto

```text
CheckInAerolinea-Proyecto2/
├── CheckinAerolinea.slnx
├── CheckInAerolinea.slnLaunch.user
├── CheckInAPI/
│   ├── Program.cs                  # arranque, DI, EF Core y pipeline
│   ├── Controllers/
│   │   ├── PasajeroController.cs   # /api/Pasajero
│   │   ├── PasajeController.cs     # /api/Pasaje
│   │   └── EquipajeController.cs   # /api/Equipaje
│   ├── Services/
│   │   ├── PasajeroService.cs      # reglas del pasajero
│   │   ├── PasajeService.cs        # reglas del pasaje
│   │   └── EquipajeService.cs      # reglas de equipajes
│   ├── Modelos/
│   │   ├── Pasajero.cs
│   │   ├── Pasaje.cs
│   │   ├── Equipaje.cs
│   │   ├── IPasajeroRepository.cs
│   │   ├── Requests/               # datos que recibe la API
│   │   └── Exceptions/             # excepciones de validación
│   ├── Persistencia/
│   │   ├── CheckInDbContext.cs     # mapeo EF Core
│   │   ├── PasajeroRepositoryEF.cs # persistencia en SQLite
│   │   └── PasajeroRepositoryArchivo.cs # versión anterior, comentada
│   ├── appsettings.json
│   └── Properties/launchSettings.json
└── CheckInWeb/
    ├── Program.cs                  # DI, HttpClient y pipeline
    ├── Components/
    │   ├── App.razor               # HTML único (Blazor Server)
    │   ├── Routes.razor            # router de páginas
    │   ├── _Imports.razor          # using globales
    │   ├── Layout/                 # encabezado, menú, reconexión
    │   ├── Pages/
    │   │   ├── Home.razor          # resumen
    │   │   ├── Pasajeros.razor     # lista y búsqueda
    │   │   ├── PasajeroNuevo.razor # alta
    │   │   ├── PasajeroDetalle.razor # datos, pasaje y equipajes
    │   │   ├── Error.razor
    │   │   └── NotFound.razor
    │   └── Shared/
    │       ├── FormularioPasajero.razor
    │       ├── FormularioPasaje.razor
    │       ├── FormularioEquipaje.razor
    │       ├── PasajeroTarjeta.razor
    │       ├── Alerta.razor
    │       ├── Cargando.razor
    │       └── Metrica.razor
    ├── Models/                     # modelos de lectura y datos de formularios
    ├── Services/
    │   ├── IPasajeroService.cs
    │   ├── PasajeroApiClient.cs    # llamadas HTTP a la API
    │   ├── ResultadoApi.cs         # resultado sin excepciones
    │   └── ApiOptions.cs
    ├── wwwroot/app.css
    └── appsettings.Development.json
```

## Arquitectura

### Recorrido de un pedido

```text
Navegador
   │  SignalR
   ▼
Blazor Server (página .razor)
   │  IPasajeroService
   ▼
PasajeroApiClient  ──HTTP──►  Controller
                                 │
                                 ▼
                              Service
                                 │
                                 ▼
                       IPasajeroRepository
                                 │
                                 ▼
                         EF Core / SQLite
```

### Capas de la API

| Capa | Archivos | Responsabilidad |
|---|---|---|
| Controladores | `Controllers/*.cs` | Recibir HTTP, leer ruta/cuerpo y traducir el resultado a `200`, `201`, `400` o `404`. No tienen reglas de negocio. |
| Servicios | `Services/*.cs` | Aplicar las reglas, validar contra el repositorio y devolver tuplas `(éxito, mensaje)` o `null` si no existe. Atrapan las excepciones esperadas. |
| Repositorio | `IPasajeroRepository`, `PasajeroRepositoryEF` | Aislar la persistencia. La interfaz permite cambiar archivo por SQLite sin tocar controladores ni servicios. |
| Modelos | `Modelos/*.cs` | Representar el dominio y validar en los constructores (documento, nombre, peso, códigos de pasaje). |
| Requests | `Modelos/Requests/*.cs` | DTO con lo que envía el cliente (`[FromBody]`). |
| Persistencia | `CheckInDbContext` | Mapear clases a tablas y relaciones de EF Core. |

### Manejo de errores

No hay manejador global de excepciones ni `ProblemDetails`.

- Los servicios atrapan las excepciones esperadas (`DatosInvalidosException`, `EquipajeException`) y devuelven `(false, mensaje)`.
- Los controladores traducen ese resultado a `BadRequest(mensaje)`.
- La API responde los errores como **texto plano**.
- La web lee ese texto y lo muestra al usuario; no propaga excepciones a la pantalla.
- Un error inesperado (por ejemplo, base caída) sí termina en `500`.

## Endpoints de la API

La API no tiene autenticación. Los IDs y parámetros marcados con `{...}` van en la ruta; los datos de alta/edición van en el cuerpo JSON (`[FromBody]`).

### Pasajeros

| Método | Ruta | Cuerpo | Éxito | Errores |
|---|---|---|---|---|
| GET | `/api/Pasajero` | — | `200` lista de pasajeros | — |
| GET | `/api/Pasajero/{id}` | — | `200` pasajero | `404` si no existe |
| GET | `/api/Pasajero/documento/{documento}` | — | `200` pasajero | `404` si no existe |
| POST | `/api/Pasajero` | `PasajeroRequest` | `201` con `{ id, mensaje }` y `Location` | `400` datos inválidos o documento duplicado |
| PUT | `/api/Pasajero/{id}` | `PasajeroRequest` | `200` mensaje | `400` si no existe, datos inválidos o documento duplicado |
| DELETE | `/api/Pasajero/{id}` | — | `200` mensaje | `400` si no existe |

`PasajeroRequest`:

```json
{
  "nombre": "Ada",
  "apellido": "Lovelace",
  "documento": "45783452",
  "pasajeroFrecuente": "F1"
}
```

`nombre` y `documento` son obligatorios. `apellido` y `pasajeroFrecuente` son opcionales. El documento es único.

### Pasaje

| Método | Ruta | Cuerpo | Éxito | Errores |
|---|---|---|---|---|
| GET | `/api/Pasaje/{idPasajero}` | — | `200` pasaje | `404` si el pasajero no existe o no tiene pasaje |
| POST | `/api/Pasaje/{idPasajero}` | `PasajeRequest` | `201` mensaje | `400` si el pasajero no existe o los datos son inválidos |
| DELETE | `/api/Pasaje/{idPasajero}` | — | `200` mensaje | `400` si no existe o no tiene pasaje |

`PasajeRequest`:

```json
{
  "tipoVuelo": "I",
  "tipoTarifa": "P",
  "nroVuelo": "AR1766"
}
```

Códigos válidos:

- `tipoVuelo`: `N` (Nacional) o `I` (Internacional).
- `tipoTarifa`: `P` (Primera), `B` (Business), `PE` (Premium Economy) o `F` (Economy).
- `nroVuelo`: no puede estar vacío.

El POST crea el pasaje si no existe o lo reemplaza si ya existía.

### Equipajes

| Método | Ruta | Cuerpo | Éxito | Errores |
|---|---|---|---|---|
| GET | `/api/Equipaje/{idPasajero}` | — | `200` lista de equipajes | `404` si el pasajero no existe |
| POST | `/api/Equipaje/{idPasajero}` | `EquipajeRequest` | `201` mensaje | `400` si no hay pasaje, se excede la cantidad o el peso |
| PUT | `/api/Equipaje/{idPasajero}/{idEquipaje}` | `EquipajeRequest` | `200` mensaje | `400` si no existe o el peso se excede |
| DELETE | `/api/Equipaje/{idPasajero}/{idEquipaje}` | — | `200` mensaje | `400` si no existe |

`EquipajeRequest`:

```json
{ "pesoKg": 9 }
```

### Códigos y convenciones

- `[Route("api/[controller]")]`: `[controller]` es el nombre de la clase sin el sufijo `Controller`. Por eso `PasajeroController` responde en `/api/Pasajero`.
- `201 Created` se usa al crear (pasajero, pasaje o equipaje).
- `400 Bad Request` se usa para errores de negocio en operaciones (POST, PUT, DELETE).
- `404 Not Found` se usa al consultar por GET un recurso que no existe.
- Los mensajes de error son texto plano, por ejemplo: `Peso excedido: 12kg para el item 1 supera el límite de 10kg para este vuelo.`

## Persistencia

- Motor: **SQLite**, archivo `CheckInAPI/checkin.db`.
- ORM: **Entity Framework Core**.
- La cadena de conexión está en `CheckInAPI/appsettings.json`:

```json
"ConnectionStrings": {
  "CheckInDb": "Data Source=checkin.db"
}
```

- Al iniciar, `Program.cs` ejecuta `Database.EnsureCreated()`. Si la base o las tablas no existen, las crea. **No se usan migraciones.**
- `CheckInDbContext` define:
  - Tabla `Pasajeros`.
  - Tabla `Pasajes` (relación 1 a 1 con el pasajero).
  - Tabla `Equipajes` (relación 1 a N con el pasajero).
  - Índice único sobre `Documento`.
- `PasajeroRepositoryEF`:
  - Lee con `AsNoTracking()` para que los cambios se guarden solo al llamar a `Actualizar`.
  - Actualiza con `Find` + `SaveChanges`.
  - Detecta el documento duplicado por la restricción de SQLite y devuelve `false`.
- `IPasajeroRepository` es el contrato común. `PasajeroRepositoryArchivo` (persistencia en texto) quedó comentado como referencia; se puede reactivar cambiando el registro en `Program.cs`.

### Reiniciar la base de datos

Detener la API, borrar `CheckInAPI/checkin.db` y volver a iniciarla. `EnsureCreated` la crea vacía.

> Si cambia el modelo (por ejemplo, se agrega una columna), `EnsureCreated` no actualiza una base existente. En desarrollo, borrar el archivo y dejar que se regenere.

## Reglas de negocio

### Pasajero

- `nombre` y `documento` no pueden estar vacíos.
- `documento` es único.
- `apellido` y `pasajeroFrecuente` son opcionales.
- Al modificar un pasajero se conservan su pasaje y sus equipajes.

### Pasaje

- Un pasajero tiene como máximo un pasaje.
- `tipoVuelo` debe ser `N` o `I`.
- `tipoTarifa` debe ser `P`, `B`, `PE` o `F`.
- `nroVuelo` no puede estar vacío.
- Si se elimina el pasaje, también se eliminan los equipajes del pasajero (sus límites dependen del pasaje).

### Equipajes

- El peso debe ser mayor a cero.
- El pasajero debe tener un pasaje asignado.
- Cantidad máxima según tarifa:

| Tarifa | Equipajes permitidos |
|---|---|
| `P` | 1 |
| `B` | 1 |
| `F` | 2 |
| `PE` | 3 |

- Peso máximo según el ítem y el tipo de vuelo:

| Ítem | Nacional (`N`) | Internacional (`I`) |
|---|---|---|
| 1.º | 8 kg | 10 kg |
| 2.º y 3.º | 15 kg | 23 kg |

## Aplicación web

- **Blazor Server**: los componentes se ejecutan en el servidor y el navegador recibe los cambios por SignalR.
- `App.razor` usa `InteractiveServerRenderMode(prerender: false)` para que `OnInitializedAsync` no se ejecute dos veces y la API no reciba pedidos duplicados.
- Las páginas dependen de `IPasajeroService`, no de `HttpClient` ni de la URL de la API.
- `PasajeroApiClient` implementa ese servicio:
  - Arma las peticiones HTTP.
  - Lee el cuerpo de error en texto plano.
  - Convierte todo a `ResultadoApi` (`Exito`, `Mensaje`, `Codigo`).
  - Si no hay conexión, devuelve el mensaje "No se pudo conectar con el servidor. Intente nuevamente.".
- `HttpClient` se registra en `Program.cs` con la `BaseAddress` de `Api:BaseUrl` y un timeout de 10 segundos.
- Los formularios (`EditForm` + `DataAnnotationsValidator`) validan del lado de la web para mejorar la experiencia, pero **la API es la que decide**.
- Los errores de la API se muestran debajo del campo correspondiente, con el mismo estilo que una validación. Los mensajes de éxito aparecen arriba de la página.
- Páginas:
  - `/`: resumen de pasajeros y equipajes.
  - `/pasajeros`: lista con buscador y eliminación.
  - `/pasajeros/nuevo`: alta; al crear navega al detalle con el `id` devuelto por la API.
  - `/pasajeros/{id}`: datos, pasaje y equipajes del pasajero.

## Probar la API

En desarrollo, el documento OpenAPI está disponible en:

```text
http://localhost:5008/openapi/v1.json
```

No hay Swagger UI instalado. Se puede usar el archivo `CheckInAPI/CheckInAerolinea.http` de Visual Studio, Postman, Insomnia o `curl`.

Ejemplos:

```powershell
# Listar pasajeros
curl.exe http://localhost:5008/api/Pasajero

# Crear un pasajero (PowerShell: el JSON va entre comillas simples)
curl.exe -X POST http://localhost:5008/api/Pasajero `
  -H "Content-Type: application/json" `
  -d '{"nombre":"Ada","apellido":"Lovelace","documento":"45783452","pasajeroFrecuente":"F1"}'

# Ver un pasajero
curl.exe http://localhost:5008/api/Pasajero/1
```

## Problemas comunes

| Síntoma | Causa probable | Solución |
|---|---|---|
| La web muestra "No se pudo conectar con el servidor" | La API no está corriendo o la URL no coincide | Iniciar `CheckInAPI` y revisar `Api:BaseUrl` |
| `Failed to bind to address ... address already in use` | Otro proceso ocupa el puerto | Cerrar la instancia anterior o cambiar el puerto en `launchSettings.json` |
| La web no arranca y avisa de `Api:BaseUrl` | Falta la configuración en el entorno actual | Definir `Api:BaseUrl` o la variable `Api__BaseUrl` |
| Los cambios de modelo no aparecen en la base | `EnsureCreated` no migra una base existente | Detener la API, borrar `checkin.db` y reiniciar |
| `database is locked` | Hay otra instancia de la API usando el archivo | Cerrar la otra instancia |
| El depurador frena en una validación | Es una excepción no esperada; las de negocio se atrapan en los servicios | Revisar el mensaje y el stack trace |

## Decisiones de diseño

- **Sin manejador global de errores**: los errores esperados son valores (`(éxito, mensaje)`), no excepciones que atraviesan el framework.
- **`400` para errores de negocio** y **`404` solo para GET de recursos inexistentes**.
- **`201` con `{ id, mensaje }`** al crear un pasajero, para que la web navegue directo al detalle.
- **Interfaz de repositorio**: permite cambiar la persistencia (archivo/SQLite) sin tocar controladores ni servicios.
- **Blazor Server**: evita configurar CORS y permite reutilizar C# en todo el flujo.
- **Sin autenticación, sin pruebas automatizadas y sin migraciones**: el proyecto es académico y usa `EnsureCreated`.

## Material de estudio

- [Cuestionario de repaso (HTML)](MaterialDeEstudio/cuestionario.html)
- [Guía de estudio](MaterialDeEstudio/guia-de-estudio.md)
- [Preguntas abiertas de repaso](MaterialDeEstudio/preguntas-abiertas.md)

## Comandos útiles

```powershell
# Compilar
dotnet build CheckinAerolinea.slnx

# Ejecutar API
dotnet run --project CheckInAPI\CheckInAerolinea.csproj --launch-profile http

# Ejecutar web
dotnet run --project CheckInWeb\CheckInWeb.csproj --launch-profile http

# Ver qué proceso ocupa un puerto (Windows)
netstat -ano | findstr :5008
netstat -ano | findstr :5200
```

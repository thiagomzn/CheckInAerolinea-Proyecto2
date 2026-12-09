# Guía de estudio · CheckIn Aerolínea

Resumen de los temas del proyecto para preparar la evaluación de Seminario de Lenguajes II.

---

## 1. Qué es el proyecto

Dos aplicaciones que trabajan juntas:

| Proyecto | Tecnología | Rol |
|---|---|---|
| `CheckInAPI` | ASP.NET Core Web API + EF Core + SQLite | Reglas de negocio y persistencia |
| `CheckInWeb` | Blazor Server | Interfaz de usuario |

Dominio: un **pasajero** puede tener un **pasaje** y varios **equipajes**. El pasaje define el tipo de vuelo y la tarifa; de ahí salen los límites de equipaje.

---

## 2. Recorrido completo de un pedido

```text
Navegador
   │ SignalR
   ▼
Página Blazor (.razor)
   │ IPasajeroService
   ▼
PasajeroApiClient ── HTTP ──► Controller
                                │
                                ▼
                             Service
                                │
                                ▼
                      IPasajeroRepository
                                │
                                ▼
                        EF Core → SQLite
```

Puntos clave:

- La página **no** usa `HttpClient`: usa `IPasajeroService`.
- El controlador **no** tiene reglas: solo traduce a HTTP.
- El servicio aplica las reglas y devuelve tuplas.
- El repositorio aísla la persistencia.
- Blazor Server llama a la API desde el servidor, por eso **no hace falta CORS**.

---

## 3. Endpoints

### Pasajeros

| Método | Ruta | Cuerpo | Éxito | Error |
|---|---|---|---|---|
| GET | `/api/Pasajero` | — | 200 lista | — |
| GET | `/api/Pasajero/{id}` | — | 200 | 404 |
| GET | `/api/Pasajero/documento/{documento}` | — | 200 | 404 |
| POST | `/api/Pasajero` | `PasajeroRequest` | 201 `{ id, mensaje }` | 400 |
| PUT | `/api/Pasajero/{id}` | `PasajeroRequest` | 200 mensaje | 400 |
| DELETE | `/api/Pasajero/{id}` | — | 200 mensaje | 400 |

`PasajeroRequest`: `nombre`, `apellido`, `documento`, `pasajeroFrecuente`.

### Pasaje

| Método | Ruta | Cuerpo | Éxito | Error |
|---|---|---|---|---|
| GET | `/api/Pasaje/{idPasajero}` | — | 200 | 404 |
| POST | `/api/Pasaje/{idPasajero}` | `PasajeRequest` | 201 mensaje | 400 |
| DELETE | `/api/Pasaje/{idPasajero}` | — | 200 mensaje | 400 |

`PasajeRequest`: `tipoVuelo` (`N`/`I`), `tipoTarifa` (`P`/`B`/`PE`/`F`), `nroVuelo`.

El POST crea o reemplaza el pasaje: un pasajero tiene como máximo uno.

### Equipajes

| Método | Ruta | Cuerpo | Éxito | Error |
|---|---|---|---|---|
| GET | `/api/Equipaje/{idPasajero}` | — | 200 lista | 404 |
| POST | `/api/Equipaje/{idPasajero}` | `EquipajeRequest` | 201 mensaje | 400 |
| PUT | `/api/Equipaje/{idPasajero}/{idEquipaje}` | `EquipajeRequest` | 200 mensaje | 400 |
| DELETE | `/api/Equipaje/{idPasajero}/{idEquipaje}` | — | 200 mensaje | 400 |

`EquipajeRequest`: `{ "pesoKg": 9 }`.

### Convenciones

- `[Route("api/[controller]")]`: `[controller]` es el nombre de la clase sin `Controller`.
- `[FromBody]`: los datos vienen en el cuerpo JSON.
- Crear → **201**; operación con error de negocio → **400**; GET inexistente → **404**.
- Los errores son **texto plano**, no `ProblemDetails`.

---

## 4. Capas y responsabilidades

| Capa | Archivos | Qué hace | Qué NO hace |
|---|---|---|---|
| Controlador | `Controllers/*.cs` | Recibe HTTP, toma ruta/cuerpo y responde `Ok`, `Created`, `BadRequest`, `NotFound`. | No valida reglas ni accede a la base. |
| Servicio | `Services/*.cs` | Aplica reglas, consulta el repositorio, atrapa excepciones esperadas y devuelve tuplas. | No conoce HTTP. |
| Repositorio | `IPasajeroRepository`, `PasajeroRepositoryEF` | Lee y guarda pasajeros, pasajes y equipajes. | No conoce HTTP ni reglas de negocio. |
| Modelo | `Modelos/*.cs` | Representa el dominio y valida en el constructor. | No conoce la base ni HTTP. |
| Request | `Modelos/Requests/*.cs` | DTO con lo que envía el cliente. | No tiene lógica. |
| Persistencia | `CheckInDbContext` | Mapea clases a tablas y relaciones. | No tiene reglas. |

### Manejo de errores

```text
Modelo lanza DatosInvalidosException
        │
        ▼
Servicio la atrapa → devuelve (false, "mensaje")
        │
        ▼
Controlador → BadRequest("mensaje")
        │
        ▼
Web recibe el texto y lo muestra
```

- No hay manejador global ni `UseExceptionHandler` en la API.
- Los errores esperados son **valores**, no excepciones que atraviesan el framework.
- Un error inesperado (base caída, bug) sí produce **500**.

---

## 5. Persistencia

### Archivo vs. base de datos

| | Archivo de texto | SQLite |
|---|---|---|
| Clase | `PasajeroRepositoryArchivo` (comentada) | `PasajeroRepositoryEF` |
| Contrato | `IPasajeroRepository` | `IPasajeroRepository` |
| Id | Se calcula con `Max + 1` | Lo genera la base |
| Búsquedas | Recorre la lista | Consultas EF Core |

Ambos son intercambiables porque implementan la misma interfaz.

### Cómo se integró la base de datos

1. Se creó `PasajeroRepositoryEF : IPasajeroRepository`.
2. Se creó `CheckInDbContext` con el mapeo de tablas y relaciones.
3. Se agregó la cadena de conexión en `appsettings.json`.
4. En `Program.cs`:
   - `AddDbContext<CheckInDbContext>(... UseSqlite(...))`.
   - `AddScoped<IPasajeroRepository, PasajeroRepositoryEF>()`.
   - `Database.EnsureCreated()` al arrancar.
5. **No se tocaron controladores ni servicios**: la inyección de dependencias permitió cambiar solo la implementación.

### Detalles de EF Core

- `EnsureCreated()` crea la base y las tablas si no existen. **No hay migraciones.** Si cambia el modelo, hay que borrar `checkin.db` en desarrollo.
- `AsNoTracking()`: las lecturas devuelven entidades que EF no sigue. Los cambios se guardan solo en `Actualizar`.
- `Find` + `SaveChanges`: se usa en las actualizaciones y bajas.
- `Pasaje` es **owned** 1 a 1 (tabla `Pasajes`).
- `Equipajes` es **owned** 1 a N (tabla `Equipajes`).
- `Documento` tiene **índice único**: protege ante dos altas simultáneas que pasen la validación del servicio.
- `DbUpdateException` con código SQLite 19 → el repositorio devuelve `false` (documento duplicado).
- `AddScoped`: una instancia por petición HTTP.

### Reiniciar la base

Detener la API, borrar `CheckInAPI/checkin.db` y volver a iniciar. Se crea vacía.

---

## 6. Reglas de negocio

### Pasajero

- `nombre` y `documento`: obligatorios.
- `documento`: único.
- `apellido` y `pasajeroFrecuente`: opcionales.
- Al actualizar, se conservan pasaje y equipajes.

### Pasaje

- Uno por pasajero.
- `tipoVuelo`: `N` o `I`.
- `tipoTarifa`: `P`, `B`, `PE` o `F`.
- `nroVuelo`: no vacío.
- Si se elimina el pasaje, se eliminan los equipajes (sin pasaje no hay límites que aplicar).

### Equipajes

- Peso mayor a cero.
- Requiere pasaje.
- Cantidad según tarifa:

| Tarifa | Máximo |
|---|---|
| `P` | 1 |
| `B` | 1 |
| `F` | 2 |
| `PE` | 3 |

- Peso según ítem y vuelo:

| Ítem | Nacional | Internacional |
|---|---|---|
| 1.º | 8 kg | 10 kg |
| 2.º y 3.º | 15 kg | 23 kg |

---

## 7. Web (Blazor Server)

- Los componentes se ejecutan en el servidor; el navegador recibe los cambios por **SignalR**.
- `App.razor` usa `InteractiveServerRenderMode(prerender: false)` para que `OnInitializedAsync` no se ejecute dos veces.
- `HttpClient` se registra con `BaseAddress = Api:BaseUrl` y timeout de 10 segundos.
- `PasajeroApiClient`:
  - Arma las rutas (`api/Pasajero`, `api/Pasaje`, `api/Equipaje`).
  - Lee el cuerpo de error en texto plano.
  - Devuelve `ResultadoApi` (`Exito`, `Mensaje`, `Codigo`).
  - Ante fallo de conexión devuelve "No se pudo conectar con el servidor. Intente nuevamente.".

### Páginas

| Ruta | Página | Qué hace |
|---|---|---|
| `/` | `Home` | Resumen calculado con la lista de pasajeros |
| `/pasajeros` | `Pasajeros` | Lista, buscador en memoria y eliminación |
| `/pasajeros/nuevo` | `PasajeroNuevo` | Alta; navega al detalle con el id devuelto |
| `/pasajeros/{id}` | `PasajeroDetalle` | Datos, pasaje y equipajes |
| `/not-found` | `NotFound` | URL sin página |
| `/Error` | `Error` | Respaldo de errores no esperados |

### Componentes compartidos

- `FormularioPasajero`, `FormularioPasaje`, `FormularioEquipaje`: validan con `EditForm` + `DataAnnotationsValidator` y avisan al padre con `AlGuardar`. No llaman a la API.
- `PasajeroTarjeta`: muestra un pasajero y avisa con `AlEliminar`.
- `Alerta`: mensaje de info, éxito o error.
- `Cargando`: indicador de espera.
- `Metrica`: número del resumen.

### Validación y errores

- La web valida para dar feedback rápido, pero **la API decide**.
- El error de la API se muestra debajo del campo, con estilo `validation-message`.
- Los mensajes de éxito aparecen arriba.
- El alta navega a `/pasajeros/{id}` usando el id de la respuesta.

---

## 8. Cómo responder las preguntas del examen

### Pregunta 1: elegir una funcionalidad y explicar endpoint, verbo, datos y respuestas

Estructura sugerida:

1. **Funcionalidad**: alta de un pasajero.
2. **Endpoint**: `POST /api/Pasajero`.
3. **Verbo**: POST porque crea un recurso.
4. **Datos**: cuerpo JSON con `PasajeroRequest` (`nombre`, `apellido`, `documento`, `pasajeroFrecuente`). El controlador lo recibe con `[FromBody]`.
5. **Respuestas**:
   - `201 Created` con `{ id, mensaje }` y `Location`.
   - `400 Bad Request` si falla la validación del modelo, el documento está duplicado o falla la persistencia.
6. **Recorrido**: controlador → `PasajeroService` → `IPasajeroRepository` → `PasajeroRepositoryEF` → SQLite.
7. **Validación**: el modelo exige nombre y documento; el servicio controla el duplicado; la base tiene índice único.

### Pregunta 2: cambios para integrar persistencia en base de datos

1. Nueva clase `PasajeroRepositoryEF` que implementa `IPasajeroRepository`.
2. `CheckInDbContext` con el mapeo de `Pasajeros`, `Pasajes` y `Equipajes`.
3. Cadena de conexión en `appsettings.json`.
4. Registro en `Program.cs`: `AddDbContext`, `AddScoped<IPasajeroRepository, PasajeroRepositoryEF>` y `EnsureCreated`.
5. **Controladores y servicios no cambiaron**: dependen de la interfaz y la implementación se inyecta. Ese es el beneficio del patrón repositorio + DI.

---

## 9. Archivos clave

| Archivo | Para qué sirve |
|---|---|
| `CheckInAPI/Program.cs` | DI, EF Core, pipeline y `EnsureCreated` |
| `CheckInAPI/Controllers/PasajeroController.cs` | Endpoints de pasajeros |
| `CheckInAPI/Services/PasajeroService.cs` | Reglas y tuplas |
| `CheckInAPI/Modelos/Pasajero.cs` | Validación del dominio |
| `CheckInAPI/Persistencia/PasajeroRepositoryEF.cs` | Acceso a SQLite |
| `CheckInAPI/Persistencia/CheckInDbContext.cs` | Mapeo de tablas |
| `CheckInWeb/Program.cs` | `HttpClient`, `ApiOptions` y DI |
| `CheckInWeb/Services/PasajeroApiClient.cs` | Llamadas HTTP y `ResultadoApi` |
| `CheckInWeb/Components/Pages/PasajeroDetalle.razor` | Datos, pasaje y equipajes |
| `CheckInWeb/Components/Shared/Formulario*.razor` | Formularios reutilizables |

---

## 10. Errores típicos que conviene no cometer

- Decir que el controlador valida reglas de negocio: **no**, eso es del servicio.
- Decir que la web llama a la API desde el navegador: **no**, lo hace el servidor de Blazor.
- Decir que se usan migraciones: **no**, se usa `EnsureCreated`.
- Decir que los errores de negocio devuelven 409: **no**, devuelven **400**.
- Decir que un GET inexistente devuelve 400: **no**, devuelve **404**.
- Decir que el alta devuelve 200: **no**, devuelve **201** con `{ id, mensaje }`.
- Decir que hay que tocar servicios y controladores para cambiar la persistencia: **no**, alcanza con una nueva implementación y el registro en `Program.cs`.
- Decir que el formulario guarda: **no**, avisa al padre y el padre llama al servicio.
- Decir que `EnsureCreated` actualiza el esquema: **no**, solo crea si no existe.

---

## 11. Repaso rápido

- **API**: controlador → servicio → repositorio → EF Core → SQLite.
- **Errores**: tuplas `(éxito, mensaje)`; sin manejador global.
- **Persistencia**: `IPasajeroRepository`; SQLite con `EnsureCreated`; `AsNoTracking` en lecturas.
- **Reglas**: documento único; un pasaje por pasajero; equipajes según tarifa y vuelo.
- **Web**: Blazor Server; `IPasajeroService`; `ResultadoApi`; formularios que avisan al padre.
- **Códigos**: 201 al crear; 400 error de negocio; 404 GET inexistente.
- **Config**: API en `5008`; web en `5200`; `Api:BaseUrl` en `CheckInWeb/appsettings.Development.json`.

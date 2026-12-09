# Preguntas abiertas de repaso

Preguntas del estilo del archivo de ejemplo del examen: explicar con el código a la vista, nombrando endpoints, capas, archivos y decisiones.

**Cómo practicar**

1. Elegí una pregunta y respondé en voz alta o por escrito, sin abrir la checklist.
2. Nombres concretos: archivo, clase, método, verbo HTTP y código de respuesta.
3. Recién después abrí **“Ver qué debería incluir”** y compará.
4. Si faltó algo, volvé al archivo indicado y reformulá la respuesta.

No hay respuestas completas a propósito: la idea es que las construyas.

---

## Parte A — Como la pregunta 1 del ejemplo: funcionalidad, endpoint y respuestas

### 1. Listado de equipajes de un pasajero

**Consigna.** Explicá qué endpoint invoca el listado de equipajes de un pasajero, con qué verbo HTTP, qué datos viajan en la petición y qué respuestas puede devolver la API.

<details>
<summary>Ver qué debería incluir</summary>

- `GET /api/Equipaje/{idPasajero}`.
- El `idPasajero` va en la ruta; no hay cuerpo.
- `200 OK` con la lista de equipajes (`id`, `pesoKg`).
- `404 Not Found` con mensaje si el pasajero no existe.
- Recorrido: `EquipajeController` → `EquipajeService` → `IPasajeroRepository` → `PasajeroRepositoryEF`.
- Archivos: `CheckInAPI/Controllers/EquipajeController.cs`, `Services/EquipajeService.cs`.

</details>

### 2. Modificación del peso de un equipaje

**Consigna.** Explicá cómo se modifica el peso de un equipaje existente: endpoint, verbo, datos enviados y respuestas posibles. Mencioná qué validaciones se aplican.

<details>
<summary>Ver qué debería incluir</summary>

- `PUT /api/Equipaje/{idPasajero}/{idEquipaje}`.
- Cuerpo `EquipajeRequest`: `{ "pesoKg": 9 }`.
- `200 OK` con mensaje si sale bien.
- `400 Bad Request` si el pasajero o el equipaje no existen, o si el peso supera el límite.
- El servicio busca el equipaje, conserva su posición como número de ítem y valida peso y tipo de vuelo.
- Archivos: `EquipajeController.cs`, `EquipajeService.cs`, `Modelos/Equipaje.cs`.

</details>

### 3. Eliminación de un pasajero

**Consigna.** Explicá qué pasa cuando se elimina un pasajero: endpoint, verbo, datos, respuestas y qué ocurre con su pasaje y sus equipajes.

<details>
<summary>Ver qué debería incluir</summary>

- `DELETE /api/Pasajero/{id}`.
- No lleva cuerpo; el id va en la ruta.
- `200 OK` con mensaje si se elimina.
- `400 Bad Request` si el pasajero no existe.
- El repositorio elimina el pasajero y, por las relaciones owned de EF Core, también su pasaje y sus equipajes.
- Archivos: `PasajeroController.cs`, `PasajeroService.cs`, `PasajeroRepositoryEF.cs`, `CheckInDbContext.cs`.

</details>

### 4. Alta de un pasaje

**Consigna.** Explicá cómo se carga un pasaje a un pasajero: endpoint, verbo, estructura del cuerpo, respuestas y validaciones.

<details>
<summary>Ver qué debería incluir</summary>

- `POST /api/Pasaje/{idPasajero}`.
- Cuerpo `PasajeRequest`: `tipoVuelo`, `tipoTarifa`, `nroVuelo`.
- `201 Created` con mensaje si sale bien.
- `400 Bad Request` si el pasajero no existe o los datos son inválidos.
- Validaciones: `tipoVuelo` `N`/`I`, `tipoTarifa` `P`/`B`/`PE`/`F`, `nroVuelo` no vacío.
- Si el pasajero ya tenía pasaje, el POST lo reemplaza.
- Archivos: `PasajeController.cs`, `PasajeService.cs`, `Modelos/Pasaje.cs`.

</details>

### 5. Consulta de un pasajero por documento

**Consigna.** Explicá el endpoint que busca un pasajero por documento, el verbo, qué datos recibe y qué respuestas puede devolver. ¿En qué se diferencia de buscar por id?

<details>
<summary>Ver qué debería incluir</summary>

- `GET /api/Pasajero/documento/{documento}`.
- El documento va en la ruta; no hay cuerpo.
- `200 OK` con el pasajero si existe.
- `404 Not Found` con mensaje si no existe.
- La diferencia es solo el criterio de búsqueda: el id es la clave primaria y el documento es único, pero no es la clave.
- Archivos: `PasajeroController.cs`, `PasajeroService.cs`, `PasajeroRepositoryEF.cs`.

</details>

### 6. Eliminación del pasaje y su efecto en los equipajes

**Consigna.** Explicá qué endpoint elimina el pasaje de un pasajero, qué respuestas puede dar y por qué también se eliminan los equipajes.

<details>
<summary>Ver qué debería incluir</summary>

- `DELETE /api/Pasaje/{idPasajero}`.
- `200 OK` con mensaje si se elimina.
- `400 Bad Request` si el pasajero no existe o no tiene pasaje.
- Los límites de equipaje dependen de la tarifa y del tipo de vuelo del pasaje. Sin pasaje no hay reglas que aplicar, así que `PasajeService` limpia la lista de equipajes.
- Archivos: `PasajeController.cs`, `PasajeService.cs`.

</details>

### 7. Actualización de los datos de un pasajero

**Consigna.** Explicá cómo se actualizan los datos de un pasajero, qué se envía, qué respuestas hay y qué pasa con su pasaje y sus equipajes.

<details>
<summary>Ver qué debería incluir</summary>

- `PUT /api/Pasajero/{id}`.
- Cuerpo `PasajeroRequest`.
- `200 OK` con mensaje si sale bien.
- `400 Bad Request` si no existe, si el documento ya pertenece a otro pasajero o si los datos son inválidos.
- El servicio crea el pasajero actualizado y le copia el pasaje y los equipajes existentes antes de guardar.
- Archivos: `PasajeroController.cs`, `PasajeroService.cs`.

</details>

---

## Parte B — Como la pregunta 2 del ejemplo: persistencia, capas y DI

### 8. Integración de SQLite

**Consigna.** Explicá los cambios necesarios para pasar de persistencia en archivo a SQLite. Mencioná qué cambió en la capa de interfaz (controladores) y en la de negocio (servicios).

<details>
<summary>Ver qué debería incluir</summary>

- Nueva clase `PasajeroRepositoryEF` que implementa `IPasajeroRepository`.
- `CheckInDbContext` con el mapeo de `Pasajeros`, `Pasajes` y `Equipajes`.
- Cadena de conexión en `CheckInAPI/appsettings.json`.
- En `Program.cs`: `AddDbContext`, `AddScoped<IPasajeroRepository, PasajeroRepositoryEF>` y `Database.EnsureCreated()`.
- **Controladores y servicios no cambiaron**: dependen de la interfaz y la implementación se inyecta.
- Archivos: `Persistencia/PasajeroRepositoryEF.cs`, `Persistencia/CheckInDbContext.cs`, `Program.cs`.

</details>

### 9. Volver a la persistencia en archivo

**Consigna.** Si hubiera que volver a guardar en un archivo de texto, ¿qué cambios harías y qué capas no tocarías? Explicá el rol de `IPasajeroRepository`.

<details>
<summary>Ver qué debería incluir</summary>

- Descomentar o reactivar `PasajeroRepositoryArchivo`.
- Registrarlo en `Program.cs` como implementación de `IPasajeroRepository`, indicando la ruta del archivo.
- Quitar o reemplazar el registro de `PasajeroRepositoryEF`.
- No tocar controladores ni servicios: siguen dependiendo de la interfaz.
- El repositorio de archivo usa `Pasajero.ToString()` y `Pasajero.FromString()` para serializar.
- Archivos: `Persistencia/PasajeroRepositoryArchivo.cs`, `Program.cs`, `Modelos/Pasajero.cs`.

</details>

### 10. Patrón repositorio e inyección de dependencias

**Consigna.** Explicá para qué sirve `IPasajeroRepository` y cómo se relaciona con `AddScoped<IPasajeroRepository, PasajeroRepositoryEF>()`. ¿Qué ventaja tiene para cambiar la persistencia?

<details>
<summary>Ver qué debería incluir</summary>

- La interfaz define el contrato de persistencia.
- Los servicios dependen de la interfaz, no de una clase concreta.
- `AddScoped` le dice al contenedor de DI qué implementación entregar y con qué vida útil (una por request).
- Cambiar de archivo a SQLite (o a otra base) solo requiere una nueva implementación y cambiar el registro.
- También facilita pruebas con una implementación falsa.
- Archivos: `Modelos/IPasajeroRepository.cs`, `Program.cs`, `Services/*.cs`.

</details>

### 11. `EnsureCreated` y migraciones

**Consigna.** Explicá qué hace `Database.EnsureCreated()` al iniciar la API. ¿Qué diferencia tiene con las migraciones? ¿Qué pasa si cambia el modelo y la base ya existe?

<details>
<summary>Ver qué debería incluir</summary>

- `EnsureCreated` crea la base y las tablas si no existen.
- No ejecuta migraciones ni actualiza un esquema existente.
- Si el modelo cambia, la base vieja no se modifica: en desarrollo hay que borrar `checkin.db` y dejar que se regenere.
- En un sistema real convendría usar migraciones para no perder datos.
- Archivo: `CheckInAPI/Program.cs`, `Persistencia/CheckInDbContext.cs`.

</details>

### 12. `AsNoTracking` y guardado explícito

**Consigna.** Explicá por qué las consultas del repositorio usan `AsNoTracking()` y cómo se guardan los cambios. ¿Qué pasaría si no se usara?

<details>
<summary>Ver qué debería incluir</summary>

- `AsNoTracking()` devuelve entidades que EF no sigue, como copias.
- Los cambios no se guardan solos: hay que llamar a `Actualizar`.
- `Actualizar` busca la entidad con `Find`, copia los valores con `SetValues`, reemplaza pasaje/equipajes y llama a `SaveChanges`.
- Así el repositorio se comporta como el de archivo y evita modificaciones accidentales.
- Archivo: `Persistencia/PasajeroRepositoryEF.cs`.

</details>

### 13. Documento único y concurrencia

**Consigna.** El servicio comprueba si el documento ya existe y la base también tiene un índice único. Explicá por qué se necesitan las dos cosas y qué hace el repositorio si el INSERT falla por duplicado.

<details>
<summary>Ver qué debería incluir</summary>

- La comprobación del servicio da un mensaje claro en el caso normal.
- Entre la comprobación y el INSERT, otra petición podría insertar el mismo documento.
- El índice único de la base impide el duplicado en esa carrera.
- `PasajeroRepositoryEF.Agregar` atrapa `DbUpdateException` cuando el código de SQLite es 19 y devuelve `false`.
- El servicio traduce ese `false` a “Ya existe un pasajero con el mismo documento” y el controlador responde `400`.
- Archivos: `PasajeroService.cs`, `PasajeroRepositoryEF.cs`, `CheckInDbContext.cs`.

</details>

### 14. Mapeo de pasaje y equipajes como tipos owned

**Consigna.** Explicá cómo se guardan el pasaje y los equipajes en la base. ¿Qué tablas se generan y qué relación tienen con el pasajero?

<details>
<summary>Ver qué debería incluir</summary>

- `Pasaje` es owned 1 a 1: tabla `Pasajes`, clave foránea `PasajeroId`.
- `Equipajes` es owned 1 a N: tabla `Equipajes`, clave foránea `PasajeroId`.
- Se configuran con `OwnsOne` y `OwnsMany` en `CheckInDbContext`.
- No tienen identidad propia fuera del pasajero: se leen y se guardan con él.
- El `Id` del equipaje lo asigna el servicio, por eso se marca `ValueGeneratedNever`.
- Archivo: `Persistencia/CheckInDbContext.cs`.

</details>

---

## Parte C — Errores y validación

### 15. Recorrido de un error de validación

**Consigna.** Seguí el recorrido de un error de validación desde que el modelo detecta un dato inválido hasta que la web muestra el mensaje. ¿Dónde se lanza y dónde se atrapa?

<details>
<summary>Ver qué debería incluir</summary>

- El constructor del modelo lanza `DatosInvalidosException` (o `EquipajeException`).
- El servicio la atrapa y devuelve `(false, mensaje)`.
- El controlador responde `BadRequest(mensaje)` con texto plano.
- `PasajeroApiClient` lee el cuerpo y arma `ResultadoApi.Falla`.
- La página muestra el mensaje debajo del campo correspondiente.
- No hay manejador global ni `ProblemDetails`.
- Archivos: `Modelos/*.cs`, `Services/*.cs`, `Controllers/*.cs`, `PasajeroApiClient.cs`.

</details>

### 16. ¿Cuándo 400, 404 o 500?

**Consigna.** Explicá cuándo la API devuelve `400`, `404`, `201` y `500`. Dame un ejemplo de cada uno.

<details>
<summary>Ver qué debería incluir</summary>

- `201`: se creó un recurso (alta de pasajero, pasaje o equipaje).
- `400`: error de negocio en POST/PUT/DELETE (datos inválidos, duplicado, peso excedido, recurso inexistente en una operación).
- `404`: GET de un recurso que no existe.
- `500`: error inesperado, por ejemplo la base caída o un bug no controlado.
- Archivos: los tres controladores y `Program.cs`.

</details>

### 17. Validación en la web y en la API

**Consigna.** ¿Qué valida la web y qué valida la API? ¿Por qué se valida en los dos lados? ¿Cuál es la fuente de verdad?

<details>
<summary>Ver qué debería incluir</summary>

- La web usa `DataAnnotations` y `EditForm` para dar feedback rápido (campos obligatorios, peso mayor a cero).
- La API valida en los modelos y servicios: documento único, códigos de pasaje, cantidad y peso de equipajes.
- La web no puede reemplazar la validación de la API porque alguien podría llamar a la API directamente.
- La API es la fuente de verdad.
- Archivos: `CheckInWeb/Models/*.cs`, `Modelos/*.cs`, `Services/*.cs`.

</details>

### 18. La API no responde

**Consigna.** ¿Qué hace la web si la API está caída o tarda demasiado? ¿Dónde se maneja y qué ve el usuario?

<details>
<summary>Ver qué debería incluir</summary>

- `PasajeroApiClient.Intentar` atrapa `HttpRequestException`, `TaskCanceledException` y `JsonException`.
- Devuelve `ResultadoApi.Falla` con “No se pudo conectar con el servidor. Intente nuevamente.”.
- El `HttpClient` tiene un timeout de 10 segundos.
- La página muestra el mensaje en una `Alerta` sin romperse.
- Archivos: `CheckInWeb/Services/PasajeroApiClient.cs`, `CheckInWeb/Program.cs`, páginas.

</details>

---

## Parte D — Web y Blazor

### 19. Carga del detalle de un pasajero

**Consigna.** Explicá qué ocurre desde que se abre `/pasajeros/1` hasta que se muestran los datos, el pasaje y los equipajes.

<details>
<summary>Ver qué debería incluir</summary>

- La ruta asigna `Id = 1` por `@page "/pasajeros/{Id:int}"`.
- `OnParametersSetAsync` llama a `Cargar`.
- La página usa `IPasajeroService.ObtenerPorIdAsync(1)`.
- `PasajeroApiClient` hace `GET /api/Pasajero/1`.
- La API responde `200` con el pasajero o `404`.
- La página guarda el pasajero en `pasajero` o muestra el error.
- Mientras tanto se ve `<Cargando />`.
- Archivos: `PasajeroDetalle.razor`, `PasajeroApiClient.cs`, `PasajeroController.cs`.

</details>

### 20. Alta de un pasajero desde el formulario

**Consigna.** Explicá el recorrido completo desde que el usuario completa el formulario de alta hasta que ve el detalle del pasajero creado.

<details>
<summary>Ver qué debería incluir</summary>

- `FormularioPasajero` valida con `EditForm` y avisa al padre con `AlGuardar`.
- `PasajeroNuevo` llama a `Servicio.CrearAsync(datos)`.
- `PasajeroApiClient` hace `POST /api/Pasajero` con `DatosPasajero`.
- La API responde `201` con `{ id, mensaje }` o `400` con el error.
- Si sale bien, `NavigationManager.NavigateTo($"pasajeros/{id}")`.
- Si falla, se muestra el mensaje.
- Archivos: `FormularioPasajero.razor`, `PasajeroNuevo.razor`, `PasajeroApiClient.cs`, `PasajeroController.cs`.

</details>

### 21. Blazor Server, CORS y prerender

**Consigna.** Explicá por qué la web no necesita CORS y qué efecto tiene `InteractiveServerRenderMode(prerender: false)`.

<details>
<summary>Ver qué debería incluir</summary>

- Blazor Server ejecuta los componentes en el servidor; el navegador solo recibe cambios por SignalR.
- Las llamadas HTTP a la API las hace el servidor de Blazor con `HttpClient`, no el navegador.
- Por eso no hay una petición cross-origin desde JavaScript y no hace falta CORS.
- `prerender: false` evita que `OnInitializedAsync` se ejecute dos veces y que la API reciba pedidos duplicados.
- Archivos: `CheckInWeb/Program.cs`, `Components/App.razor`.

</details>

### 22. Formularios compartidos y `EventCallback`

**Consigna.** Explicá cómo se reutiliza `FormularioPasajero` para el alta y para la edición. ¿Quién llama a la API y cómo se comunica el formulario con la página?

<details>
<summary>Ver qué debería incluir</summary>

- El formulario recibe `Datos`, `Guardando`, `TextoBoton`, `Error`, `AlGuardar` y `AlCancelar` por parámetros.
- No llama a la API: solo valida y ejecuta `AlGuardar.InvokeAsync()`.
- La página padre decide si es alta (`CrearAsync`) o edición (`ModificarAsync`).
- Así se evita duplicar el formulario y la lógica de validación.
- Archivos: `FormularioPasajero.razor`, `PasajeroNuevo.razor`, `PasajeroDetalle.razor`.

</details>

---

## Parte E — Reglas de negocio

### 23. Reglas de equipaje

**Consigna.** Explicá todas las reglas que se aplican al agregar o modificar un equipaje y dónde están implementadas.

<details>
<summary>Ver qué debería incluir</summary>

- Peso mayor a cero (`Equipaje`).
- El pasajero debe tener pasaje.
- Cantidad máxima: `P` y `B` = 1, `F` = 2, `PE` = 3.
- Peso máximo del 1.º: 8 kg nacional, 10 kg internacional.
- Peso máximo del 2.º y 3.º: 15 kg nacional, 23 kg internacional.
- Se implementan en `EquipajeService`; las excepciones se atrapan y se devuelven como mensaje.
- Archivos: `Services/EquipajeService.cs`, `Modelos/Equipaje.cs`, `Modelos/Exceptions/EquipajeExceptions.cs`.

</details>

### 24. Eliminar el pasaje y sus equipajes

**Consigna.** ¿Por qué al eliminar el pasaje también se eliminan los equipajes? ¿Dónde está esa regla?

<details>
<summary>Ver qué debería incluir</summary>

- Los límites de equipaje dependen de la tarifa y del tipo de vuelo del pasaje.
- Sin pasaje no hay reglas que aplicar.
- `PasajeService.EliminarPasaje` pone `Pasaje = null` y limpia `Equipajes`.
- Luego guarda el pasajero actualizado en el repositorio.
- Archivo: `Services/PasajeService.cs`.

</details>

### 25. Documento duplicado

**Consigna.** Explicá qué pasa si se intenta crear o actualizar un pasajero con un documento que ya existe. ¿Qué respuestas se ven en cada caso?

<details>
<summary>Ver qué debería incluir</summary>

- En el alta: el servicio busca por documento y devuelve `(false, "Ya existe...")`; el controlador responde `400`.
- En la actualización: se permite el mismo documento del mismo pasajero, pero se rechaza si pertenece a otro.
- También está el índice único de la base como respaldo ante concurrencia.
- La web muestra el mensaje debajo del formulario.
- Archivos: `PasajeroService.cs`, `PasajeroRepositoryEF.cs`, `CheckInDbContext.cs`.

</details>

---

## Parte F — Integradoras y diagnóstico

### 26. Agregar una funcionalidad de punta a punta

**Consigna.** Elegí una funcionalidad nueva (por ejemplo, listar pasajeros por tipo de vuelo o cambiar la cantidad máxima de equipajes de una tarifa) y explicá qué cambios harías en cada capa: modelo, servicio, controlador, repositorio, cliente web y página.

<details>
<summary>Ver qué debería incluir</summary>

- Definir el contrato: endpoint, verbo, datos de entrada y respuestas.
- Si es una consulta: controlador + método en el servicio + consulta en el repositorio.
- Si es una regla: cambiar el servicio y sus mensajes.
- Si cambia el modelo: actualizar `CheckInDbContext` y recrear la base en desarrollo.
- En la web: método en `IPasajeroService`, implementación en `PasajeroApiClient`, uso en la página.
- No duplicar lógica de negocio en el controlador ni en la página.
- Archivos: los de la capa correspondiente.

</details>

### 27. Cambiar SQLite por otro motor

**Consigna.** Si hubiera que usar SQL Server en lugar de SQLite, ¿qué cambiarías y qué no? Justificá con el patrón repositorio y la inyección de dependencias.

<details>
<summary>Ver qué debería incluir</summary>

- Cambiar el proveedor de EF Core (`UseSqlServer` en lugar de `UseSqlite`).
- Cambiar la cadena de conexión.
- Ajustar el `DbContext` si hay diferencias de mapeo.
- Registrar el repositorio y el contexto en `Program.cs`.
- No tocar controladores ni servicios: dependen de `IPasajeroRepository`.
- Considerar migraciones en lugar de `EnsureCreated` para un entorno real.
- Archivos: `Program.cs`, `appsettings.json`, `CheckInDbContext.cs`, `PasajeroRepositoryEF.cs`.

</details>

### 28. Diagnosticar un equipaje de 12 kg aceptado

**Consigna.** Un usuario reporta que un equipaje de 12 kg se guardó cuando el límite era 10 kg. Explicá cómo lo investigarías capa por capa y en qué archivo mirarías primero.

<details>
<summary>Ver qué debería incluir</summary>

- Reproducir desde la web y mirar la petición: `POST /api/Equipaje/{idPasajero}` con `{ pesoKg: 12 }`.
- Verificar el pasaporte del pasajero: tipo de vuelo y tarifa.
- Revisar `EquipajeService.verificarPesoEquipaje`: límite según `nroItem` y `tipoVuelo`.
- Revisar si el ítem es el 1.º o posterior: los límites cambian.
- Confirmar que la excepción se atrapa y se devuelve como `400`.
- Revisar el estado de la base y el orden de los equipajes.
- Archivos: `EquipajeService.cs`, `EquipajeController.cs`, `PasajeroDetalle.razor`.

</details>

### 29. Por qué tuplas y no excepciones

**Consigna.** Explicá por qué los servicios devuelven `(bool exito, string mensaje)` en lugar de lanzar excepciones para los errores esperados. ¿Qué ventaja tiene para el depurador y para el controlador?

<details>
<summary>Ver qué debería incluir</summary>

- Los errores de negocio son esperables: documento duplicado, peso excedido, pasajero inexistente.
- No se usan excepciones para el flujo normal.
- El servicio atrapa las excepciones de los modelos y las convierte en un mensaje.
- El controlador solo traduce a HTTP; no necesita `try/catch`.
- El depurador no frena en cada validación porque la excepción no atraviesa el framework.
- Las excepciones quedan para errores inesperados.
- Archivos: `Services/*.cs`, `Controllers/*.cs`.

</details>

---

## Plantilla para armar tus respuestas

```text
Funcionalidad:
Endpoint y verbo:
Datos de entrada (ruta / cuerpo):
Respuestas posibles (código + ejemplo):
Recorrido por capas:
Validaciones y errores:
Archivos que lo implementan:
```

## Autoevaluación rápida

Para cada respuesta, marcá si incluiste:

- [ ] El endpoint exacto y el verbo HTTP.
- [ ] Los datos que viajan en la ruta y en el cuerpo.
- [ ] Los códigos de respuesta y un ejemplo de cada uno.
- [ ] El recorrido por las capas (controlador → servicio → repositorio → EF/SQLite).
- [ ] Las validaciones o reglas de negocio que intervienen.
- [ ] Al menos un archivo o clase concreta del proyecto.

Si faltan dos o más puntos, volvé a responder la pregunta con el código abierto.

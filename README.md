# NovaHarvest

## Arranque

### Con Docker

Desde la carpeta raíz del proyecto, ejecutar el siguiente comando para construir las imágenes y arrancar los contenedores:

```bash
docker compose up -d --build
```

Para detener los contenedores y eliminar los recursos creados por Docker Compose:

```bash
docker compose down
```

Una vez iniciados los servicios, se puede acceder a la aplicación desde el navegador mediante las siguientes direcciones:

- **Inicio:** http://localhost:8080/
- **Catálogo:** http://localhost:8080/catalog
- **Ficha de un excedente:** http://localhost:8080/surplus/1
- **Publicar excedente:** http://localhost:8080/publish
- **Acerca de:** http://localhost:8080/about
- **Estado del servidor:** http://localhost:8080/status
- **Justificante de reserva:** http://localhost:8080/ticket
- **Hoja de estilos:** http://localhost:8080/css/site.css
- **Logotipo:** http://localhost:8080/img/logo.png

### Sin Docker

Para ejecutar el backend directamente con ASP.NET Core, entrar en la carpeta del proyecto:

```bash
cd backend/NovaHarvest.Web
```

Ejecutar la aplicación con:

```bash
dotnet run
```

ASP.NET Core mostrará en la terminal la dirección local en la que se está ejecutando la aplicación. El puerto puede variar según la configuración de cada equipo.

Utilizando la dirección que aparezca en la terminal, se puede acceder a las siguientes rutas:

- **Inicio:** `/`
- **Catálogo:** `/catalog`
- **Ficha de un excedente:** `/surplus/{id}`
- **Publicar excedente:** `/publish`
- **Acerca de:** `/about`
- **Estado del servidor:** `/status`
- **Justificante de reserva:** `/ticket`
- **Hoja de estilos:** `/css/site.css`
- **Logotipo:** `/img/logo.png`

Por ejemplo, si la terminal muestra `http://localhost:5079`, la página de inicio estará disponible en `http://localhost:5079/`.

## Arquitectura

El proyecto utiliza dos servicios cuando se ejecuta con Docker: Nginx y el backend de ASP.NET Core.

El navegador envía las peticiones a Nginx, que actúa como proxy inverso y las reenvía al backend. ASP.NET Core, mediante Kestrel y Razor Pages, genera las páginas HTML y sirve los archivos estáticos, como la hoja de estilos y el logotipo.

```text
Navegador
    |
    | HTTP: localhost:8080
    v
Nginx
Puerto 8080 del equipo -> puerto 80 del contenedor
    |
    | Proxy inverso
    | http://backend:8080
    v
ASP.NET Core (Kestrel)
Puerto interno 8080
    |
    +-- Página de inicio (/)
    +-- Catálogo (/catalog)
    +-- Ficha de un excedente (/surplus/{id})
    +-- Publicar excedente (/publish)
    +-- Acerca de (/about)
    +-- Estado del servidor (/status)
    +-- Justificante de reserva (/ticket)
    +-- CSS (/css/site.css)
    +-- Logotipo (/img/logo.png)
```

El servicio web publica el puerto 8080 del equipo y lo conecta con el puerto 80 del contenedor de Nginx. Nginx reenvía las peticiones al backend utilizando el nombre del servicio `backend` y el puerto 8080 dentro de la red de Docker.

El backend no publica ningún puerto directamente al equipo, ya que las peticiones externas pasan primero por Nginx.

Cuando se ejecuta sin Docker mediante `dotnet run`, el navegador se conecta directamente al servidor Kestrel, sin pasar por Nginx. En este caso, se utiliza la dirección y el puerto que ASP.NET Core muestra en la terminal.

Los datos del catálogo se guardan en memoria en el backend y son compartidos por todos los usuarios de la aplicación.

El archivo `Models/Surplus.cs` contiene las propiedades y los cálculos de cada excedente. El archivo `Models/Catalog.cs` contiene las categorías, los pueblos, la lista de excedentes y las funciones que permiten trabajar con el catálogo.

Al reiniciar el backend mediante `docker compose restart backend`, se pierden los excedentes publicados y se recuperan los seis excedentes iniciales.

## Páginas

En la siguiente tabla se recogen las páginas de la aplicación, indicando la URL de cada una, su archivo .cshtml y el PageModel asociado, cuando lo tiene.

| URL | Archivo `.cshtml` | PageModel |
|---|---|---|
| `/` | `Pages/Index.cshtml` | `Pages/Index.cshtml.cs` (`IndexModel`) |
| `/catalog` | `Pages/Catalog.cshtml` | `Pages/Catalog.cshtml.cs` (`CatalogModel`) |
| `/surplus/{id}` | `Pages/Surplus.cshtml` | `Pages/Surplus.cshtml.cs` (`SurplusModel`) |
| `/publish` | `Pages/Publish.cshtml` | `Pages/Publish.cshtml.cs` (`PublishModel`) |
| `/about` | `Pages/About.cshtml` | No tiene |
| `/status` | `Pages/Status.cshtml` | `Pages/Status.cshtml.cs` (`StatusModel`) |
| `/ticket` | `Pages/Reservations/Ticket.cshtml` | `Pages/Reservations/Ticket.cshtml.cs` (`TicketModel`) |

La página de inicio obtiene los datos del catálogo mediante las funciones de `Catalog.cs` y muestra un resumen con el número de excedentes, cuántos hay de cada estado, el valor total y el excedente más urgente.

La página del catálogo recibe los filtros del buscador y muestra los excedentes que cumplen esos filtros, su valor total y los kilos restantes por categoría.

La ficha de un excedente recibe su identificador a través de la URL. El método `OnGet(int id)` de `SurplusModel` utiliza la función `Catalog.FindById(id)` para buscarlo en el catálogo. Si existe, muestra sus datos y, si no existe, devuelve un error 404.

La página de publicar permite añadir nuevos excedentes al catálogo mediante un formulario.

### Archivos especiales de Pages

- **`_ViewImports.cshtml`:** permite compartir directivas entre las páginas, como `@using`, `@namespace` y `@addTagHelper`.
- **`_ViewStart.cshtml`:** indica qué estructura se utilizará por defecto en las páginas.
- **`Shared/_Layout.cshtml`:** contiene los elementos comunes de la web, como la cabecera, el menú y el pie de página. `@RenderBody()` muestra el contenido de cada página.
- **`Shared/_SurplusStatus.cshtml`:** es una vista parcial que recibe el estado de un excedente y lo muestra mediante un `@switch`. Se utiliza en el catálogo y en la ficha del excedente.

## Formularios

### Buscador del catálogo

- **URL:** `/catalog`
- **Método:** GET
- **Archivo:** `Pages/Catalog.cshtml`
- **PageModel:** `CatalogModel`

El formulario permite buscar excedentes mediante los siguientes campos.

| Campo | Nombre | Descripción |
|---|---|---|
| Producto | `search` | Texto que debe contener el nombre del producto. |
| Categoría | `category` | Categoría del excedente. |
| Pueblo | `village` | Pueblo del excedente. |
| Ocultar agotados | `hideOutOfStock` | Indica si se ocultan los excedentes agotados. |

Al pulsar el botón Buscar, los datos se envían a través de la URL y los recibe el método `OnGet(string? search, string? category, string? village, bool hideOutOfStock)` de `CatalogModel`.

El método utiliza la función `Catalog.Search()` para obtener los excedentes que cumplen los filtros seleccionados y calcula su valor total y los kilos restantes por categoría.

Después, se muestran los resultados en la tabla y se mantienen los filtros seleccionados en el formulario. Si no hay resultados, se muestra un aviso.

Al utilizar el método GET, se puede guardar o compartir una búsqueda mediante su URL.

### Publicar excedente

- **URL:** `/publish`
- **Método:** POST
- **Archivo:** `Pages/Publish.cshtml`
- **PageModel:** `PublishModel`

El formulario permite añadir un nuevo excedente al catálogo mediante los siguientes campos.

| Campo | Propiedad |
|---|---|
| Producto | `Product` |
| Categoría | `Category` |
| Productor | `Producer` |
| Pueblo | `Village` |
| Fecha de cosecha | `HarvestDate` |
| Kilos disponibles | `AvailableKg` |
| Precio por kg | `PricePerKg` |
| Nota | `Note` |

Al acceder a la página, el método `OnGet()` establece la fecha de cosecha con la fecha actual.

Las categorías y los pueblos de los desplegables se obtienen de `Catalog.Categories` y `Catalog.Villages`.

Al pulsar el botón Guardar, los datos se envían mediante POST y se recogen en las propiedades de `PublishModel` mediante el atributo `[BindProperty]`.

El método `OnPost()` utiliza la función `Catalog.Add()` para añadir el nuevo excedente al catálogo, asignándole un nuevo identificador y estableciendo los kilos reservados a cero.

Finalmente, mediante `RedirectToPage("/Catalog")`, se redirige al usuario al catálogo, donde aparece el nuevo excedente. De esta forma, al recargar la página, no se vuelve a publicar.
# Mantequilla y Vainilla – Tienda (punto de venta)

Aplicación de escritorio WPF (C#, .NET 10) con base de datos SQLite. Es el ejemplo análogo al formulario de inscripción hecho en clase, aplicado a la pastelería *Mantequilla y Vainilla*: el personal de la tienda inicia sesión y gestiona un catálogo de artículos y las ventas.

**Autora:** Karol Serrano Martín

---

## 1. Tema

- **Inicio de sesión** del empleado (usuario y contraseña) con **fecha y hora automáticas**.
- **Catálogo en cuadrícula** con búsqueda por nombre y filtro por categoría.
- **Pedido**: se elige un artículo, se ajusta la cantidad con un slider, se añade al pedido, se elige el servicio y la forma de pago y se cobra.
- Al cobrar se **descuenta el stock** y se guarda la venta.
- **Gestión del catálogo**: crear, editar y eliminar artículos.

### Usuarios de prueba

| Usuario | Contraseña |
|---|---|
| karol | 1234 |
| ana | vainilla |

## 2. Base de datos (`tienda_mv.db`)

| Tabla | Contenido |
|---|---|
| Empleados | Id, Usuario (único), Contrasena (hash SHA-256), Nombre |
| Accesos | Id, EmpleadoId, FechaHora (cada inicio de sesión) |
| Categorias | Id, Nombre (único) |
| Articulos | Id, Nombre, Descripcion, Precio, Stock, Icono, CategoriaId |
| Ventas | Id, Fecha, EmpleadoId, Servicio, MetodoPago, Recargo, Total |
| LineasVenta | Id, VentaId, ArticuloId, Cantidad, PrecioUnitario |

### Relaciones

```
Empleados (1) ──< Accesos (N)
Empleados (1) ──< Ventas (N)
Categorias (1) ──< Articulos (N)      ON DELETE RESTRICT
Ventas (1) ──< LineasVenta (N)        ON DELETE CASCADE
Articulos (1) ──< LineasVenta (N)
```

`Ventas` y `Articulos` forman una relación **N:M** a través de `LineasVenta`. Las contraseñas no se guardan en claro.

## 3. Estructura del proyecto

```
Models/      Empleado, Categoria, Articulo, LineaCarrito
Database/    Db (conexión y utilidades), EmpleadoDb, CategoriaDb, ArticuloDb, VentaDb, Seguridad
Ventanas/    LoginWindow, TiendaWindow, ArticuloWindow
App.xaml     Colores y estilos globales
tienda_mv.db Base de datos SQLite
```

Se sigue la misma organización que en clase: la clase `Db` (Abrir, Inicializar, Ejecutar, Consultar) y una clase `XxxDb` por entidad con el CRUD.

## 4. Componentes del ejemplo de clase y dónde se usan

| Componente | Uso en la tienda |
|---|---|
| Label con tecla de acceso y `Target` | Todos los campos (`_Usuario`, `_Contraseña`, `_Buscar`, `_Cantidad`…) |
| TextBox | Usuario, búsqueda, cantidad, nombre, descripción y precio del artículo |
| PasswordBox | Contraseña del login |
| RadioButton (con `RadioButton.Checked`) | Servicio (En tienda / Para llevar / A domicilio), que recalcula el total, y forma de pago |
| Slider enlazado a un TextBox (TwoWay) | Cantidad del artículo y stock en la ventana de artículo |
| ListBox con `ItemTemplate` | Cuadrícula de artículos (con `WrapPanel`) y lista del pedido |
| ComboBox | Filtro por categoría, categoría e icono del artículo |
| CheckBox que activa un botón | "Confirmo el pedido con el cliente" activa **Cobrar** |
| Botones y MessageBox | Añadir, Quitar, Limpiar, Cobrar, Guardar, confirmaciones y errores |
| Fecha y hora automáticas | `DispatcherTimer` en el login y en la cabecera de la tienda |


## 5. Decisión estética

Misma identidad que el proyecto de la tienda: tonos cálidos de repostería.

| Color | Hex | Uso |
|---|---|---|
| Crema | `#FAF3E8` | Fondo de las ventanas |
| Vainilla | `#FFFDF9` | Paneles y tarjetas |
| Canela | `#8C583A` | Títulos, precios e iconos |
| Caramelo | `#D49A6A` | Borde al pasar el ratón por un artículo |
| Chocolate | `#3B2820` | Texto principal |
| Salvia | `#5A8F69` | Botones principales y artículo seleccionado |
| Frambuesa | `#C85A53` | Mensajes de error |
| Rosa pálido | `#F4DAD7` | Botones de quitar, eliminar y cancelar |

Los artículos se representan con **emojis** como icono (se ven en el color canela de la paleta), así el proyecto no depende de archivos de imagen. Los artículos agotados se muestran atenuados.

## 6. Notas para ejecutar el proyecto

- Abrir `TiendaMantequillaVainilla.csproj` con Visual Studio 2026 (o una versión con soporte para .NET 10) y la carga de trabajo *Desarrollo de escritorio con .NET*.
- El paquete NuGet `System.Data.SQLite.Core` se restaura solo al compilar (hace falta internet la primera vez).
- `tienda_mv.db` está en la carpeta del proyecto con *Copy to Output Directory = Copy if newer*. Si faltara, la aplicación crea las tablas y los datos de ejemplo al arrancar.
- Los datos que se guardan al probar la aplicación quedan en la copia de `bin\Debug\net10.0-windows`; la base de datos entregada conserva los datos de ejemplo.
- No se puede eliminar un artículo que ya se ha vendido (se le puede poner stock 0) ni modificar el catálogo con un pedido sin cobrar.

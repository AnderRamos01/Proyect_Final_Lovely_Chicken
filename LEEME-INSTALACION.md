# Lovely Chicken — cliente, pedidos y pagos

## Abrir el proyecto

1. Conserva una copia de tu proyecto anterior y una copia de seguridad de tu base de datos.
2. Extrae este ZIP en una carpeta nueva (no dentro del proyecto anterior).
3. Abre ProyectoDiseño.csproj con Visual Studio compatible con .NET 10.
4. Conserva tu conexión de SQL Server en appsettings.json. La conexión recibida usa localhost\\SQLEXPRESS y la base ProyectoDiseño. No se incluye una copia de la base ni se cambian tus usuarios existentes.
5. En Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes, selecciona ProyectoDiseño como proyecto predeterminado y ejecuta Update-Database. La migración de pedidos y pagos viene incluida; no ejecutes Add-Migration otra vez.
6. Ejecuta con el perfil https. Las cookies de sesión y autenticación requieren HTTPS.

## Primer uso

- Administrador: entra con tu cuenta existente, abre Carta y categorías, crea una categoría y después productos con sus precios reales. No se inventaron platos, importes ni promociones.
- Cliente: registra otra cuenta (rol Cliente), entra y prueba Nuestra carta > Añadir > Mi carrito. Ajusta cantidades y guarda los cambios antes de confirmar.
- Confirma un pedido para recoger, con teléfono y medio de pago. Se guarda el pedido y su detalle; todavía NO se registra una venta.
- Administrador: abre Pedidos y pagos, actualiza la bandeja y entra al detalle. Puedes enviar a cocina, marcar listo y, una vez pagado, entregado.
- Para cobrar: abre una caja con su saldo inicial, verifica el dinero recibido y confirma el pago en el detalle. Se registra una venta vinculada a la caja. Repetir la confirmación no debe crear otra venta.
- Cliente: Mis pedidos permite revisar el estado, el importe y la confirmación del pago. Usa Actualizar para consultar cambios. No hay notificaciones en tiempo real.

## Configurar Yape y delivery

En appsettings.json, sección Tienda:

- YapeNumero: número real del negocio.
- YapeTitular: nombre real que debe ver el cliente en Yape.
- YapeQrRuta: opcional, por ejemplo /images/yape-qr.png. Copia tu QR REAL a wwwroot/images/yape-qr.png. No se genera un QR de pago ficticio.
- Direccion y Horario: información real del local.
- DeliveryHabilitado: true cuando el negocio ofrezca delivery.
- TarifaDelivery: importe real en soles (número JSON con punto decimal). El valor inicial 0 no implica una tarifa comercial acordada; configura el importe antes de habilitar delivery.
- PosDelivery: true solamente si el repartidor dispone de POS. Si es false, tarjeta queda disponible solo para recoger.

Yape aparece deshabilitado mientras falten número o titular. Al habilitarlo, el cliente confirma el pedido, ve los datos de pago y envía su número de operación. El estado pasa a POR_VERIFICAR. Solo el administrador verifica en la cuenta del negocio y confirma PAGADO. No hay integración automática con Yape.

Tarjeta significa pago presencial mediante POS. No se solicitan ni almacenan números de tarjeta, CVV ni claves, y no hay pasarela en línea. Efectivo se confirma al recibir el dinero.

## Qué se implementó

- Inicio del cliente con bienvenida, carta filtrable por nombre/categoría, indicadores propios y carrito.
- Carrito por usuario en sesión; cantidades y observaciones por producto. Se pierde al cerrar sesión o reiniciar el servidor.
- Entrega para recoger o delivery configurable, perfil con teléfono/dirección/referencia.
- Precios calculados en servidor, revisión del total antes de confirmar y token para evitar pedidos duplicados por reenvío del formulario.
- Historial y detalle filtrados por el identificador del cliente autenticado.
- Pagos separados de la preparación del pedido: PENDIENTE, POR_VERIFICAR y PAGADO.
- Bandeja administrativa, cambios de estado controlados, confirmación de cobro transaccional y control de concurrencia con rowversion.
- Catálogo administrativo mínimo para crear categorías y crear/editar productos y disponibilidad.
- Acceso restringido por rol, formularios POST con antiforgery y registro público únicamente como Cliente.

## Límites de esta entrega

No incluye procesamiento bancario en línea, envío de correos, restablecimiento de contraseña, facturación electrónica, reserva de stock ni descuento automático de insumos. La apertura de caja incluida sirve para registrar las ventas; el cierre y conciliación detallada siguen siendo parte del módulo de caja pendiente. Las cuentas Mozo/Cocina/Cajero todavía no tienen su propio inicio: la gestión añadida es exclusiva de Administrador. El catálogo usa tarjetas tipográficas, sin fotografías inventadas ni carga de imágenes.

La fecha del día usa la hora local del servidor; para el local, configura la zona horaria de Perú en Windows. Para operación pública se requiere revisar límites de intentos de login, recuperación de cuentas y despliegue HTTPS.

## Comprobación en tu equipo

1. Cliente A confirma un pedido y lo ve en Mis pedidos.
2. Cliente B no debe poder abrir /Cliente/Detalle/ID del cliente A (404).
3. Un cliente no debe poder abrir /GestionPedidos ni /Catalogo ni /Administrador (acceso denegado).
4. Enviar una referencia Yape no debe generar una venta ni marcar PAGADO.
5. Confirmar el pago desde administración con caja abierta debe generar una sola venta.
6. Cambiar un precio después de llenar el carrito exige revisar el nuevo total antes de confirmar.
7. Pedido pagado no se puede cancelar por el flujo simple; no hay proceso de reembolso en esta versión.
8. Un pedido entregado/cancelado no admite retrocesos de estado.

## Validación realizada en esta entrega

Compilación con .NET SDK 10.0.402 y EF Core 10.0.13: 0 errores. Las dos advertencias corresponden al nombre `database` de la migración original. Se generó y revisó el script SQL de la migración, sin ejecutarlo contra tu SQL Server. La conexión de Windows y los cobros con datos reales deben comprobarse en tu equipo.

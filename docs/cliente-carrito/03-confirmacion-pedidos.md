# Revisión técnica de confirmación de pedidos

**Responsable:** Huamán Guevara, Jhenry Alexander  
**Módulo:** Cliente y carrito de compras  
**Fecha:** 01/12/2026  
**Versión analizada:** cb43058  
**Método:** Análisis estático del código con asistencia de IA.

## 1. Archivos revisados

- Controllers/ClienteController.cs
- ViewsModels/CheckoutViewModel.cs
- Services/CarritoService.cs
- Models/Pedido.cs
- Data/AppDbContex.cs

## 2. Validaciones identificadas

- Verificación de la disponibilidad de productos.
- Validación del carrito vacío.
- Comprobación del usuario activo.
- Validación del tipo de atención.
- Verificación de mesas disponibles.
- Validación de los medios de pago.
- Recálculo del importe en el servidor.
- Prevención de pedidos duplicados mediante un token de confirmación e índice único.

## 3. Observaciones técnicas

El sistema admite tres modalidades de atención: salón, para llevar y delivery.

El importe total se calcula utilizando los precios recuperados desde la base de datos. Si el importe cambia antes de confirmar, el usuario debe revisar nuevamente el total.

El pedido se registra inicialmente con estado REGISTRADO y estado de pago PENDIENTE.

La utilización de un token de confirmación permite reconocer solicitudes repetidas y reducir el riesgo de generar pedidos duplicados.

## 4. Casos de prueba propuestos

- Confirmar un pedido válido.
- Intentar confirmar un carrito vacío.
- Confirmar un pedido cuyo precio haya cambiado.
- Repetir una solicitud de confirmación.
- Seleccionar una mesa no disponible.
- Solicitar delivery cuando esté deshabilitado.

Las pruebas funcionales quedan pendientes de ejecución.

## 5. Recomendación

Verificar el comportamiento ante solicitudes simultáneas de clientes que seleccionen una misma mesa disponible.

## 6. Conclusión

El proceso de confirmación incorpora validaciones orientadas a la integridad de los pedidos y la consistencia de los importes.

Esta revisión no modifica el código fuente.

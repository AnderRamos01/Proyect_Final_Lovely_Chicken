# Revisión técnica del historial y seguimiento de pedidos

**Responsable:** Huamán Guevara, Jhenry Alexander  
**Módulo:** Cliente y carrito de compras  
**Fecha:** 01/12/2026  
**Versión analizada:** cb43058  
**Método:** Análisis estático del código con asistencia de IA.

## 1. Archivos revisados

- Controllers/ClienteController.cs
- Views/Cliente/Pedidos.cshtml
- Views/Cliente/Detalle.cshtml

## 2. Funcionalidades identificadas

- Consulta de los últimos 100 pedidos del cliente.
- Ordenamiento cronológico descendente.
- Visualización del detalle y total del pedido.
- Seguimiento del estado de preparación.
- Consulta independiente del estado de pago.
- Registro de referencias de operaciones realizadas mediante Yape.
- Restricción de acceso a pedidos de otros clientes.

## 3. Observaciones técnicas

El controlador filtra los pedidos mediante el identificador del usuario autenticado. Cuando se solicita un pedido inexistente o perteneciente a otro cliente, devuelve una respuesta HTTP 404.

El proceso de seguimiento diferencia los estados de preparación de los estados de pago.

La referencia de una operación mediante Yape establece el estado POR_VERIFICAR, sin confirmar automáticamente la recepción del dinero.

## 4. Casos de prueba propuestos

- Consultar el historial de pedidos propios.
- Intentar acceder al pedido de otro cliente.
- Consultar un pedido inexistente.
- Verificar la visualización del estado de preparación.
- Registrar una referencia de pago mediante Yape.
- Intentar registrar una referencia en un pedido cancelado o pagado.

Las pruebas funcionales quedan pendientes de ejecución.

## 5. Recomendaciones

Evaluar la incorporación de paginación para consultar pedidos anteriores al límite de 100 registros y mecanismos de actualización automática de estados.

## 6. Conclusión

El módulo incorpora mecanismos de seguimiento, aislamiento de información por usuario y diferenciación entre la preparación y el pago del pedido.

Esta revisión no modifica el código fuente.

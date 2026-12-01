# Revisión de validaciones del carrito de compras

**Responsable:** Huamán Guevara, Jhenry Alexander  
**Módulo:** Cliente y carrito de compras  
**Fecha:** 01/12/2026  
**Versión de referencia:** cb43058  
**Método:** Análisis estático del código con asistencia de IA.

## Validaciones identificadas

| Validación | Comportamiento identificado |
|---|---|
| Cantidad por producto | Máximo 20 unidades |
| Productos diferentes | Máximo 50 por carrito |
| Disponibilidad | Producto disponible y categoría activa |
| Observaciones | Máximo 250 caracteres |
| Actualización | Cantidad cero elimina el producto |
| Seguridad | Acceso restringido al rol Cliente |

## Observaciones técnicas

El controlador valida las cantidades y la disponibilidad de productos antes de agregarlos al carrito. La gestión de las líneas de compra se realiza mediante CarritoService, utilizando la sesión del usuario.

## Pruebas propuestas

- Agregar un producto disponible.
- Intentar agregar 21 unidades.
- Intentar agregar un producto no disponible.
- Actualizar la cantidad a cero.
- Registrar observaciones superiores a 250 caracteres.

Estas pruebas quedan pendientes de ejecución.

## Conclusión

Las validaciones identificadas contribuyen a mantener la consistencia del carrito de compras. Se recomienda verificar su comportamiento mediante pruebas funcionales antes de la entrega final.

No se modifica el código fuente.

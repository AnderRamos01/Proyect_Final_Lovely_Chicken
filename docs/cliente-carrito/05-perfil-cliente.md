# Revisión técnica de la gestión del perfil del cliente

**Responsable:** Huamán Guevara, Jhenry Alexander  
**Módulo:** Cliente y carrito de compras  
**Fecha:** 01/12/2026  
**Versión analizada:** cb43058  
**Método:** Análisis estático del código con asistencia de IA.

## 1. Archivos revisados

- Controllers/ClienteController.cs
- Views/Cliente/Perfil.cshtml
- ViewsModels/ClienteViewModels.cs

## 2. Validaciones identificadas

- Nombres y apellidos obligatorios.
- Longitud máxima de 100 caracteres para nombres y apellidos.
- Validación del formato del teléfono.
- Longitud máxima de 20 caracteres para el teléfono.
- Longitud máxima de 250 caracteres para la dirección y su referencia.
- Comprobación del estado activo del usuario antes de guardar modificaciones.

## 3. Observaciones técnicas

El controlador utiliza PerfilViewModel para recibir únicamente los datos personales destinados a la actualización del perfil.

La identificación del usuario se obtiene mediante la sesión de autenticación, evitando depender de un identificador proporcionado por el formulario.

El sistema elimina espacios innecesarios al inicio y al final de los datos antes de almacenarlos mediante Entity Framework Core.

## 4. Casos de prueba propuestos

- Actualizar correctamente los datos personales.
- Intentar guardar nombres o apellidos vacíos.
- Ingresar un número telefónico con formato incorrecto.
- Superar las longitudes máximas permitidas.
- Intentar actualizar el perfil de un usuario inactivo.
- Comprobar la persistencia de los datos actualizados.

Las pruebas funcionales quedan pendientes de ejecución.

## 5. Recomendaciones

Evaluar la actualización inmediata del nombre mostrado en la sesión después de modificar el perfil y la comprobación del estado activo del usuario durante la consulta GET del perfil.

## 6. Conclusión

La gestión del perfil incorpora validaciones de entrada, persistencia de información y restricciones de acceso vinculadas al usuario autenticado.

Esta revisión no modifica el código fuente.

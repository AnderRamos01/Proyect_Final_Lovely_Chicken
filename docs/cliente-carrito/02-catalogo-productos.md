# Revisión técnica del catálogo de productos

**Responsable:** Huamán Guevara, Jhenry Alexander  
**Módulo:** Cliente y carrito de compras  
**Fecha:** 01/12/2026  
**Versión analizada:** cb43058  
**Método:** Análisis estático del código con asistencia de IA.

## 1. Archivos revisados

- Controllers/ClienteController.cs
- Views/Cliente/Index.cshtml

## 2. Funcionalidades identificadas

- Búsqueda parcial de productos por nombre.
- Filtrado por categoría.
- Visualización exclusiva de productos disponibles y categorías activas.
- Ordenamiento alfabético de productos.
- Presentación de imágenes, descripciones y precios.
- Incorporación de productos al carrito mediante solicitudes POST.
- Mensaje informativo cuando no existen resultados.

## 3. Observaciones técnicas

El controlador utiliza Entity Framework Core y AsNoTracking para consultar el catálogo sin realizar seguimiento de las entidades recuperadas.

La vista Razor presenta los resultados mediante CartaViewModel, manteniendo diferenciadas la consulta de datos y su presentación.

## 4. Casos de prueba propuestos

- Buscar un producto mediante su nombre parcial.
- Filtrar productos por categoría.
- Combinar la búsqueda y el filtro.
- Verificar que los productos no disponibles queden excluidos.
- Realizar una búsqueda sin coincidencias.

Los casos de prueba quedan pendientes de ejecución.

## 5. Recomendación

Evaluar la incorporación de paginación si aumenta considerablemente la cantidad de productos del catálogo.

## 6. Conclusión

El catálogo presenta mecanismos de filtrado, disponibilidad y presentación de productos coherentes con la arquitectura MVC.

Esta revisión no modifica el código fuente.

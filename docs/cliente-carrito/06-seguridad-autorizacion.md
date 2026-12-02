# Revisión técnica de seguridad y autorización

**Responsable:** Huamán Guevara, Jhenry Alexander  
**Módulo:** Cliente y carrito de compras  
**Fecha:** 01/12/2026  
**Versión analizada:** cb43058  
**Método:** Análisis estático del código con asistencia de IA.

## 1. Archivos revisados

- Program.cs
- Controllers/LoginControllers.cs
- Controllers/ClienteController.cs
- Services/CarritoService.cs

## 2. Mecanismos de seguridad identificados

| Mecanismo | Implementación |
|---|---|
| Autenticación | Cookies de autenticación |
| Autorización | Control de acceso mediante roles |
| Protección de contraseñas | PasswordHasher |
| Protección CSRF | Validación de tokens antiforgery |
| Protección de cookies | HttpOnly y Secure |
| Aislamiento de pedidos | Identificador del usuario autenticado |
| Aislamiento del carrito | Claves de sesión asociadas al usuario |
| Expiración de autenticación | 30 minutos con renovación deslizante |

## 3. Observaciones técnicas

El controlador del cliente restringe el acceso mediante el atributo Authorize y el rol Cliente.

La identidad del usuario se recupera mediante ClaimTypes.NameIdentifier, permitiendo asociar las operaciones con la cuenta autenticada.

Las contraseñas se verifican mediante mecanismos de hash y la aplicación configura cookies seguras para su transmisión mediante HTTPS.

El cierre de sesión elimina los datos de sesión y finaliza la autenticación.

## 4. Casos de prueba propuestos

- Intentar acceder al módulo sin autenticación.
- Intentar acceder utilizando un rol no autorizado.
- Verificar el aislamiento del carrito entre clientes.
- Intentar consultar pedidos de otro usuario.
- Enviar una solicitud POST sin token antiforgery.
- Comprobar el cierre de sesión.
- Verificar el comportamiento de la autenticación al expirar.

Las pruebas funcionales quedan pendientes de ejecución.

## 5. Recomendaciones

- Evaluar mecanismos de limitación de intentos fallidos de autenticación.
- Centralizar la comprobación del estado activo de las cuentas.
- Verificar periódicamente la configuración de seguridad durante el despliegue.

## 6. Conclusión

El sistema incorpora mecanismos de autenticación, autorización y protección de datos que contribuyen a la seguridad del módulo Cliente y Carrito de Compras. Su eficacia debe comprobarse mediante pruebas funcionales.

Esta revisión no modifica el código fuente.

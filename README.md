# Módulo Integral de Autenticación y Seguridad - Taller Automotriz (AA01)

**Asignatura:** Programación Web I (3BM Matutino)  
**Institución:** Instituto Superior Tecnológico Cordillera (ITSCO)  
**Estudiante:** Robert Elias Buri Lalangui  

## 1. Descripción del proyecto
Módulo independiente de identidad y control de acceso desarrollado en **ASP.NET Core MVC (.NET 8)** con **SQL Server**, **Entity Framework Core** y **ASP.NET Core Identity** para el sistema web de un taller automotriz. Implementa registro de clientes, inicio y cierre de sesión con cookies seguras, recuperación de cuenta mediante correo electrónico real (SMTP), gestión de perfil y administración de roles[cite: 1, 2].

## 2. Arquitectura de tres capas
El proyecto separa responsabilidades lógicas sin mezclar reglas de negocio ni consultas de datos dentro de los controladores:
* **Presentación (`Controllers/`, `Views/`):** Controladores MVC delgados, vistas Razor con Bootstrap 5 y SweetAlert2, validación de modelos y protección `[Authorize]` / `[ValidateAntiForgeryToken]`[cite: 1, 2].
* **Negocio (`Negocio/`):** Interfaces (`IAuthService`, `IUsuarioService`, `IEmailService`), servicios (`AuthService`, `UsuarioService`) y DTOs con reglas de validación, bloqueo por intentos fallidos y protección del último administrador activo[cite: 1, 2].
* **Datos (`Datos/`):** `ApplicationDbContext` heredando de `IdentityDbContext<ApplicationUser>`, migraciones de EF Core y `DbInitializer` para la inicialización de roles y cuenta administrativa[cite: 1, 2].
* **Infraestructura (`Infraestructura/`):** `SmtpEmailService` implementado con `MailKit` para el envío de enlaces reales de recuperación de contraseña[cite: 1, 3].

## 3. Requisitos e instrucciones de ejecución
1. Contar con **.NET 8 SDK** y **SQL Server / LocalDB** (`(localdb)\MSSQLLocalDB`).
2. Clonar el repositorio y abrir la solución en **Visual Studio 2022**.
3. **Base de datos:** Ejecutar `Update-Database` en la Consola del Administrador de Paquetes para aplicar las migraciones, o ejecutar el archivo `Script_TallerAutomotrizAuthDB.sql` en SQL Server Management Studio.
4. **Configuración de correo real SMTP (User Secrets):** Por seguridad, las credenciales no se incluyen en `appsettings.json`. Configúralas ejecutando en la carpeta del proyecto:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "EmailSettings:SenderEmail" "correo@gmail.com"
   dotnet user-secrets set "EmailSettings:Password" "contraseña_de_aplicacion_16_letras"
   ```
5. Ejecutar la aplicación con `F5` (`https://localhost:7018`). Al iniciar, `DbInitializer` crea automáticamente los roles `Administrador` y `Cliente` junto con el usuario administrador inicial[cite: 2].

## 4. Usuarios ficticios de prueba
* **Administrador inicial (Seeding):**
  * **Correo:** `admin@tallermecanico.ec`
  * **Contraseña:** `Admin123*`
  * **Rol:** `Administrador`
* **Cliente de prueba (Registro público):**
  * Registrar desde `/Account/Register` con cualquier correo real válido (se asigna automáticamente el rol `Cliente`)[cite: 1, 2].

## 5. Consideraciones técnicas y de seguridad
* **Gestión de contraseñas:** Se utiliza el `PasswordHasher` nativo de ASP.NET Core Identity (PBKDF2 con sal aleatoria e iteraciones), sin almacenamiento en texto plano ni hashes simples[cite: 2].
* **Cookies de sesión vs. Cookies persistentes ("Recordarme"):**
  * Cuando el usuario **no** marca *"Recordarme"* (`isPersistent = false`), se emite una **cookie de sesión** que el navegador descarta al cerrar completamente la sesión del perfil (salvo que el navegador tenga activa la opción de restaurar pestañas previas)[cite: 2, 3].
  * Cuando el usuario **sí** marca *"Recordarme"* (`isPersistent = true`), se genera una **cookie persistente** con expiración deslizante de 7 días (`ExpireTimeSpan = TimeSpan.FromDays(7)`), configurada con `HttpOnly = true`, `SecurePolicy = Always` y `SameSite = Lax`[cite: 2, 3].
  * Las ventanas de **incógnito** mantienen un contenedor aislado de cookies y no heredan la autenticación de la ventana normal[cite: 2, 3].
* **Desarrollo local (`localhost`) vs. Despliegue público:** En entorno local, los enlaces de recuperación apuntan a `https://localhost:7018/...`, por lo que únicamente funcionan en el equipo donde se ejecuta la aplicación. En producción, debe configurarse un dominio público con certificado TLS/HTTPS válido, variables de entorno en el servidor para los secretos SMTP y servicios de correo transaccional dedicados[cite: 3].

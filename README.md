# Sistema Integral de Autenticación y Seguridad

## 1. Descripción del proyecto

AutenticacionSegura es una aplicación web desarrollada con ASP.NET Core MVC que implementa un sistema integral de autenticación, autorización y administración de usuarios.

Permite registrar usuarios, iniciar y cerrar sesión, gestionar perfiles, recuperar contraseñas y controlar el acceso mediante roles.

## 2. Tecnologías utilizadas

- C#
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server
- Razor Views
- HTML5 y CSS3
- Bootstrap
- Git y GitHub

## 3. Funcionalidades principales

### Autenticación
- Registro de usuarios.
- Inicio y cierre de sesión.
- Validación de credenciales.
- Política de seguridad de contraseñas.
- Bloqueo temporal por intentos fallidos.

### Recuperación de contraseñas
- Solicitud de recuperación.
- Tokens de recuperación de un solo uso y con expiración.
- Cambio de contraseña.
- Validación de la contraseña actual.

### Administración
- Roles Cliente y Administrador.
- Consulta de usuarios registrados.
- Activación y desactivación de cuentas.
- Asignación y modificación de roles.
- Protección del último administrador activo.

### Seguridad
- Autorización basada en roles.
- Validaciones del lado del servidor.
- Protección antifalsificación (Antiforgery).
- Cookies de autenticación con configuración de seguridad.
- Protección de rutas administrativas.
- Almacenamiento seguro de contraseñas mediante ASP.NET Core Identity.

## 4. Arquitectura del proyecto

El proyecto utiliza el patrón Modelo-Vista-Controlador (MVC).

- **Controllers:** gestionan las solicitudes de la aplicación.
- **Models:** contienen las entidades y modelos de datos.
- **Services:** implementan la lógica de negocio.
- **ViewModels:** transportan información entre controladores y vistas.
- **Views:** contienen las interfaces Razor.
- **Migrations:** contienen las migraciones de Entity Framework Core.
- **wwwroot:** almacena archivos estáticos, estilos y bibliotecas.

## 5. Requisitos

- Windows.
- .NET SDK compatible con el proyecto.
- SQL Server.
- Visual Studio Code o Visual Studio.
- Git.

## 6. Instalación y ejecución

Clonar el repositorio:

```bash
git clone https://github.com/martincoe2006-hub/PROG2-3AON-B1-AA01-AutenticacionSegura-TuApellidoTuNombre.git
```

Entrar en la carpeta del proyecto:

```bash
cd AutenticacionSegura
```

Configurar la cadena de conexión a SQL Server en `appsettings.Development.json`.

Restaurar dependencias:

```bash
dotnet restore
```

Aplicar las migraciones:

```bash
dotnet ef database update
```

Ejecutar la aplicación:

```bash
dotnet run
```

Abrir en el navegador la dirección local indicada por ASP.NET Core.

## 7. Configuración de seguridad

La configuración local se almacena en `appsettings.Development.json`, archivo excluido del repositorio mediante `.gitignore`.

Para ejecutar el proyecto en otro equipo, se debe configurar una cadena de conexión válida para su instancia de SQL Server.

La recuperación de contraseñas utiliza una simulación de envío de correo en el entorno de desarrollo. Para producción se requiere configurar un proveedor de correo electrónico.

## 8. Base de datos

El sistema utiliza SQL Server y Entity Framework Core para gestionar la persistencia de datos.

ASP.NET Core Identity administra los usuarios, roles, contraseñas y mecanismos de autenticación.

## 9. Información académica

- **Estudiante:** [Nombre completo]
- **Asignatura:** Programación II
- **Proyecto:** AA01 - Módulo Integral de Autenticación y Seguridad
- **Institución:** Instituto Tecnológico Superior Cordillera

## 10. Repositorio

[GitHub - AutenticacionSegura](https://github.com/martincoe2006-hub/PROG2-3AON-B1-AA01-AutenticacionSegura-TuApellidoTuNombre)
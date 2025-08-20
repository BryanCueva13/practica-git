# Sistema de Nómina - ASP.NET Core

Un sistema simple de registro y login para empleados desarrollado con ASP.NET Core 8.0 y Razor Pages, con almacenamiento local mediante SQLite.

## Características

### ? Funcionalidades Implementadas

- **Autenticación Segura**
  - Registro de empleados con validación completa
  - Login seguro con autenticación por cookies
  - Encriptación de contraseñas con SHA256
  - Sesiones persistentes (recordar usuario)
  - Logout seguro

- **Dashboard Simple**
  - Confirmación de login exitoso
  - Mostrar información básica del empleado
  - Interfaz limpia y sencilla

- **Gestión de Empleados**
  - Modelo completo de empleado con validaciones
  - Almacenamiento seguro en base de datos local

- **Interfaz de Usuario**
  - Diseño responsivo con Bootstrap 5
  - Iconos Font Awesome
  - Formularios con validación en tiempo real
  - Mensajes de estado claros

- **Almacenamiento de Datos**
  - Base de datos SQLite local
  - Entity Framework Core
  - Creación automática de base de datos
  - Índices únicos para emails

## Tecnologías Utilizadas

- **Backend**: ASP.NET Core 8.0
- **Frontend**: Razor Pages, Bootstrap 5, Font Awesome
- **Base de Datos**: SQLite con Entity Framework Core
- **Autenticación**: Cookie Authentication
- **Validación**: Data Annotations + jQuery Validation

## Estructura del Proyecto

```
Aplicacion/
??? Data/
?   ??? ApplicationDbContext.cs     # Contexto de Entity Framework
??? Models/
?   ??? Employee.cs                 # Modelo de empleado
?   ??? ViewModels/                 # ViewModels para formularios
?       ??? LoginViewModel.cs
?       ??? RegisterViewModel.cs
??? Pages/
?   ??? Auth/                       # Páginas de autenticación
?   ?   ??? Login.cshtml[.cs]
?   ?   ??? Register.cshtml[.cs]
?   ?   ??? Logout.cshtml.cs
?   ??? Dashboard.cshtml[.cs]       # Panel simple de confirmación
?   ??? Shared/
?       ??? _Layout.cshtml          # Layout principal
??? Services/
?   ??? AuthService.cs              # Servicio de autenticación
??? wwwroot/                        # Archivos estáticos
??? Program.cs                      # Configuración de la aplicación
```

## Instalación y Configuración

### Prerrequisitos

- .NET 8.0 SDK
- Visual Studio 2022 o VS Code

### Pasos de Instalación

1. **Clonar o descargar el proyecto**
   ```bash
   git clone [url-del-repositorio]
   cd Aplicacion
   ```

2. **Restaurar paquetes NuGet**
   ```bash
   dotnet restore
   ```

3. **Compilar el proyecto**
   ```bash
   dotnet build
   ```

4. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

5. **Acceder a la aplicación**
   - Abrir navegador en: `http://localhost:5266`
   - La base de datos se crea automáticamente al primer inicio

## Uso del Sistema

### Registro de Empleados

1. Ir a la página de registro desde la página principal
2. Completar todos los campos obligatorios:
   - Nombre y apellido
   - Email (único en el sistema)
   - Contraseña (mínimo 6 caracteres)
   - Puesto de trabajo
   - Salario
3. Opcionalmente: teléfono y dirección
4. Hacer clic en "Registrar Empleado"
5. Si el registro es exitoso, se mostrará un mensaje de confirmación

### Inicio de Sesión

1. Ir a la página de login desde la página principal
2. Ingresar email y contraseña registrados
3. Opcionalmente: marcar "Recordarme" para sesión persistente
4. Hacer clic en "Iniciar Sesión"
5. Si el login es exitoso, serás redirigido al dashboard

### Dashboard

- **Confirmación de login**: Mensaje claro de que el login fue exitoso
- **Información del empleado**: Nombre, puesto y email
- **Hora de sesión**: Timestamp de cuando se inició la sesión
- **Logout**: Botón para cerrar sesión de forma segura

## Configuración

### Base de Datos

La cadena de conexión se configura en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=payroll.db"
  }
}
```

### Autenticación

Configuración en `Program.cs`:
- Tiempo de expiración: 60 minutos (configurable)
- Sesión deslizante activada
- Rutas de login/logout configuradas

## Seguridad

- **Contraseñas encriptadas** con SHA256 y salt personalizado
- **Validación de entrada** en cliente y servidor
- **Protección CSRF** automática en formularios
- **Autorización** requerida para páginas protegidas
- **Emails únicos** garantizados por índice de base de datos
- **Sesiones seguras** con expiración automática

## Base de Datos

### Esquema de la Tabla Employees

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | INTEGER (PK) | Identificador único |
| FirstName | TEXT | Nombre del empleado |
| LastName | TEXT | Apellido del empleado |
| Email | TEXT (UNIQUE) | Email de acceso |
| Password | TEXT | Contraseña encriptada |
| Phone | TEXT (NULL) | Teléfono |
| Address | TEXT (NULL) | Dirección |
| Position | TEXT | Puesto de trabajo |
| Salary | DECIMAL(18,2) | Salario |
| HireDate | TEXT | Fecha de contratación |
| IsActive | INTEGER | Estado activo/inactivo |

## Páginas del Sistema

1. **Página Principal** (`/`)
   - Bienvenida al sistema
   - Enlaces a registro y login
   - Información básica del sistema

2. **Registro** (`/Auth/Register`)
   - Formulario completo de registro
   - Validación en tiempo real
   - Confirmación de registro exitoso

3. **Login** (`/Auth/Login`)
   - Formulario de inicio de sesión
   - Opción "Recordarme"
   - Manejo de errores de autenticación

4. **Dashboard** (`/Dashboard`)
   - Confirmación de login exitoso
   - Información básica del empleado
   - Botón de logout

## Flujo de Usuario

1. **Usuario nuevo**: Página Principal ? Registro ? Login ? Dashboard
2. **Usuario existente**: Página Principal ? Login ? Dashboard
3. **Logout**: Dashboard ? Página Principal

## Contribución

Para contribuir al proyecto:

1. Fork del repositorio
2. Crear rama para nueva funcionalidad
3. Commit de cambios
4. Push a la rama
5. Crear Pull Request

## Licencia

Este proyecto está bajo la Licencia MIT.

---

**Sistema simple y eficiente desarrollado con ASP.NET Core 8.0**
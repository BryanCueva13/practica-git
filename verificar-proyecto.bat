@echo off
echo ================================================
echo     SISTEMA DE NOMINA - VERIFICACION
echo ================================================
echo.

echo [1/4] Verificando estructura del proyecto...
if exist "Models\Employee.cs" (
    echo ? Modelo Employee encontrado
) else (
    echo ? Modelo Employee NO encontrado
)

if exist "Data\ApplicationDbContext.cs" (
    echo ? DbContext encontrado
) else (
    echo ? DbContext NO encontrado
)

if exist "Services\AuthService.cs" (
    echo ? AuthService encontrado
) else (
    echo ? AuthService NO encontrado
)

echo.
echo [2/4] Verificando páginas de autenticación...
if exist "Pages\Auth\Login.cshtml" (
    echo ? Página de Login encontrada
) else (
    echo ? Página de Login NO encontrada
)

if exist "Pages\Auth\Register.cshtml" (
    echo ? Página de Registro encontrada
) else (
    echo ? Página de Registro NO encontrada
)

if exist "Pages\Dashboard.cshtml" (
    echo ? Dashboard simple encontrado
) else (
    echo ? Dashboard NO encontrado
)

echo.
echo [3/4] Verificando configuración...
if exist "appsettings.json" (
    echo ? Configuración encontrada
) else (
    echo ? Configuración NO encontrada
)

if exist "Program.cs" (
    echo ? Program.cs encontrado
) else (
    echo ? Program.cs NO encontrado
)

echo.
echo [4/4] Compilando proyecto...
dotnet build --verbosity quiet > nul 2>&1
if %ERRORLEVEL% == 0 (
    echo ? Compilación exitosa
) else (
    echo ? Error de compilación
)

echo.
echo ================================================
echo     INSTRUCCIONES PARA EJECUTAR
echo ================================================
echo.
echo 1. Abrir terminal en la carpeta del proyecto
echo 2. Ejecutar: dotnet run
echo 3. Abrir navegador en: http://localhost:5266
echo 4. Registrar un nuevo empleado
echo 5. Iniciar sesión para ver el dashboard
echo.
echo ================================================
echo     FUNCIONALIDADES DISPONIBLES
echo ================================================
echo.
echo ? Registro de empleados con validación
echo ? Login seguro con encriptación
echo ? Dashboard simple con confirmación de login
echo ? Base de datos SQLite local
echo ? Diseño responsivo con Bootstrap
echo ? Navegación sencilla
echo.
echo ================================================
echo     FLUJO DE USUARIO
echo ================================================
echo.
echo 1. Página Principal ? Registro/Login
echo 2. Completar formularios con validación
echo 3. Dashboard con mensaje de bienvenida
echo 4. Logout seguro cuando termine
echo.
echo ================================================
pause
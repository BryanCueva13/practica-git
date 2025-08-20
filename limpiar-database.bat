@echo off
echo ================================================
echo     BORRAR DATOS - SISTEMA DE NOMINA
echo ================================================
echo.

echo [1/4] Deteniendo la aplicacion si esta corriendo...
taskkill /F /IM "Aplicacion.exe" >nul 2>&1
taskkill /F /IM "dotnet.exe" >nul 2>&1

echo.
echo [2/4] Eliminando COMPLETAMENTE la base de datos...
if exist "payroll.db" (
    del "payroll.db"
    echo ? Base de datos eliminada completamente
) else (
    echo ? Base de datos no encontrada
)

echo.
echo [3/4] Limpiando archivos temporales de SQLite...
if exist "payroll.db-shm" (
    del "payroll.db-shm"
    echo ? Archivos SHM eliminados
)
if exist "payroll.db-wal" (
    del "payroll.db-wal"
    echo ? Archivos WAL eliminados
)

echo.
echo [4/4] Abriendo limpiador de sesion del navegador...
if exist "limpiar-sesion.html" (
    start "" "limpiar-sesion.html"
    echo ? Pagina de limpieza de sesion abierta
) else (
    echo ? Archivo limpiar-sesion.html no encontrado
)

echo.
echo ================================================
echo     DATOS COMPLETAMENTE BORRADOS
echo ================================================
echo.
echo ? Todos los datos han sido eliminados
echo ? La base de datos sera recreada automaticamente
echo ? Se abrio la pagina para limpiar cookies del navegador
echo ? Tendras que registrar nuevos empleados
echo.
echo Para ejecutar la aplicacion:
echo   dotnet run
echo.
echo ================================================
pause
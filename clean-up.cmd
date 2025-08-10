@echo off
echo Cleaning up Tax Management Project...
echo.

REM Navigate to Backend directory
cd /d "%~dp0Backend"
echo Changed directory to Backend

REM Drop TaxDB database if it exists
echo Dropping TaxDB database if it exists...
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "IF EXISTS (SELECT name FROM sys.databases WHERE name = 'TaxDB') DROP DATABASE TaxDB"
if %errorlevel% neq 0 (
    echo Error: Failed to drop database. Please ensure LocalDB is running.
    pause
    exit /b 1
)

echo.
echo Database cleanup completed successfully!
echo TaxDB has been dropped if it existed.
pause

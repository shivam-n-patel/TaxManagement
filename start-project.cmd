@echo off
echo Starting Tax Management Project...
echo.

REM Navigate to Backend directory
cd /d "%~dp0Backend"
echo Changed directory to Backend

REM Check if LocalDB is running and create database if it doesn't exist
echo Checking LocalDB and creating TaxDb if it doesn't exist...
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'TaxDB') CREATE DATABASE TaxDB"
if %errorlevel% neq 0 (
    echo Error: Failed to create database. Please ensure LocalDB is running.
    pause
    exit /b 1
)
echo Checking if Taxes table exists...

for /f "usebackq delims=" %%i in (`sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "USE TaxDb; IF OBJECT_ID('dbo.Taxes', 'U') IS NOT NULL PRINT 1; ELSE PRINT 0;" -h -1 -W`) do set "tableExists=%%i"

if "%tableExists%"=="1" (
    echo Taxes table exists. Skipping migrations.
) else (
    echo Running Entity Framework migrations...
    rmdir /s /q TaxManagement.Infrastructure\Migrations
    dotnet ef migrations add InitialCreate --project TaxManagement.Infrastructure --startup-project TaxManagement --output-dir Migrations
    if %errorlevel% neq 0 (
        echo Error: Failed to create migrations.
        pause
        exit /b 1
    )

    echo Updating database...
    dotnet ef database update --project TaxManagement.Infrastructure --startup-project TaxManagement
    if %errorlevel% neq 0 (
        echo Error: Failed to update database.
        pause
        exit /b 1
    )
)

REM Build the project
echo Building the project...
dotnet build
if %errorlevel% neq 0 (
    echo Error: Build failed.
    pause
    exit /b 1
)

REM Run the project
echo Starting the application...
dotnet run --project TaxManagement

echo.
echo Project started successfully!
pause

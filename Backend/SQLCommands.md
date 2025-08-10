# 🗄️ SQL Commands & LocalDB Management Guide

A comprehensive guide for managing SQL Server LocalDB instances and executing common database operations.

---

## 📋 Table of Contents
- [LocalDB Instance Management](#localdb-instance-management)
- [Database Connection](#database-connection)
- [Database Operations](#database-operations)
- [Common Commands](#common-commands)

---

## 🔧 LocalDB Instance Management

### Check All LocalDB Instances
List all available LocalDB instances on your system.

```powershell
sqllocaldb info
```

**Expected Output:**
```powershell
MSSQLLocalDB
ProjectModels
```

### Get Detailed Instance Information
Retrieve comprehensive information about a specific LocalDB instance.

```powershell
sqllocaldb info MSSQLLocalDB
```

**Expected Output:**
```powershell
Name:               MSSQLLocalDB
Version:            15.0.4382.1
Shared name:        
Owner:              POWERHOUSE\Powerhouse
Auto-create:        Yes
State:              Running
Last start time:    10-08-2025 11:41:51 PM
Instance pipe name: np:\\.\pipe\LOCALDB#C30EBD28\tsql\query
```

---

## 🔗 Database Connection

### Connect Using sqlcmd
Establish a connection to your LocalDB instance using the SQL command-line utility.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E
```

**Connection Parameters:**
- `-S`: Server name (use `(localdb)\InstanceName`)
- `-E`: Use trusted connection (Windows authentication)

---

## 🗃️ Database Operations

### List All Databases
Display all databases available in the connected instance.

```sql
SELECT name FROM sys.databases;
GO
```

**Expected Output:**
```sql
name
-------------------------------------------
master
tempdb
model
msdb
StudentDB
EmployeeDB
EmpManagementDB
BankDb
TaxDB

(10 rows affected)
```

### Create a New Database
Create a new database with a custom name.

```sql
CREATE DATABASE RandomDB;
GO
```

**Verification:**
```sql
SELECT name FROM sys.databases WHERE name = 'RandomDB';
GO
```

---

## 📝 Common Commands Cheat Sheet

| **Operation** | **Command** | **Example** |
|---------------|-------------|-------------|
| **List Instances** | `sqllocaldb info` | `sqllocaldb info` |
| **Instance Details** | `sqllocaldb info [name]` | `sqllocaldb info MSSQLLocalDB` |
| **Start Instance** | `sqllocaldb start [name]` | `sqllocaldb start MSSQLLocalDB` |
| **Stop Instance** | `sqllocaldb stop [name]` | `sqllocaldb stop MSSQLLocalDB` |
| **Delete Instance** | `sqllocaldb delete [name]` | `sqllocaldb delete OldDB` |
| **Connect** | `sqlcmd -S "(localdb)\[name]" -E` | `sqlcmd -S "(localdb)\MSSQLLocalDB" -E` |

---

## 🎯 Quick Start Workflow

1. **Check available instances:**
   ```powershell
   sqllocaldb info
   ```

2. **Start the instance (if not running):**
   ```powershell
   sqllocaldb start MSSQLLocalDB
   ```

3. **Connect to the database:**
   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E
   ```

4. **Create your database:**
   ```sql
   CREATE DATABASE MyNewDatabase;
   GO
   ```

5. **Verify creation:**
   ```sql
   SELECT name FROM sys.databases WHERE name = 'MyNewDatabase';
   GO
   ```

---

## 💡 Pro Tips

- **Instance Names**: LocalDB instances are typically named `MSSQLLocalDB` (default) or custom names
- **Authentication**: Use `-E` for Windows authentication or `-U username -P password` for SQL authentication
- **Connection Strings**: For applications, use `Server=(localdb)\MSSQLLocalDB;Database=YourDB;Trusted_Connection=True;`
- **Troubleshooting**: If connection fails, ensure the instance is running with `sqllocaldb info [name]`

---

*Last updated: August 2025*

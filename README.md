# Tax Management Project - Quick Start Guide

## Running the Project

### To Start the Project:
1. **Method 1 - Double Click**: Simply double-click on `start-project.cmd` file
2. **Method 2 - Terminal**: Open terminal/command prompt and run:
   ```
   start-project.cmd
   ```

The script will automatically:
- Create the TaxDb database (if it doesn't exist)
- Run Entity Framework migrations
- Build the project
- Start the backend API server

### To Stop the Project:
1. Press `Ctrl+C` in the terminal
2. Type `y` and press `Enter` to confirm

## Cleaning Up Project Files

### To Clean Up Database and Dependencies:
1. **Method 1 - Double Click**: Double-click on `clean-up.cmd` file
2. **Method 2 - Terminal**: Run:
   ```
   clean-up.cmd
   ```

The cleanup script will:
- Drop the TaxDb database (if it exists)
- Remove node_modules folder (if running from Frontend directory)

### To Stop Cleanup Process:
1. Press `Ctrl+C` in the terminal
2. Type `y` and press `Enter` to confirm

## Quick Reference

| Action | File to Run | Stop Command |
|--------|-------------|--------------|
| Start Project | `start-project.cmd` | `Ctrl+C` → `y` → `Enter` |
| Clean Up | `clean-up.cmd` | `Ctrl+C` → `y` → `Enter` |

## Notes
- Ensure you have LocalDB installed for database operations
- Make sure you have .NET SDK and Node.js installed
- The scripts handle directory navigation automatically

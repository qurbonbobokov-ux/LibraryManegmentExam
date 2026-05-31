# PostgreSQL Database Setup

## Issue: Password Authentication Failed

The error `28P01: password authentication failed for user "postgres"` means the connection string has the wrong password.

## Solution: Update Your Connection String

### Option 1: Using Default PostgreSQL Password (Recommended)

If you installed PostgreSQL with the default password `postgres`:

Edit: `LibraryManagement.Presentation/appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=LibraryManagement;Username=postgres;Password=postgres"
  }
}
```

**This is already set in the file, so try running again.**

### Option 2: Using Your Custom Password

If you set a different password during PostgreSQL installation:

1. Open `appsettings.Development.json`
2. Replace `password=postgres` with your actual password:

```json
"PostgreSQL": "Host=localhost;Port=5432;Database=LibraryManagement;Username=postgres;Password=YOUR_ACTUAL_PASSWORD"
```

3. Save the file
4. Run: `dotnet run`

### Option 3: Verify PostgreSQL is Running

#### On macOS with Homebrew:
```bash
# Check if PostgreSQL is running
brew services list | grep postgresql

# If not running, start it
brew services start postgresql@15

# Or use the GUI app if you installed PostgreSQL.app
```

#### On macOS with PostgreSQL.app:
1. Open Applications/PostgreSQL
2. Click "Server Settings"
3. Make sure it's running (green circle)

#### On Windows:
1. Check Services (services.msc)
2. Look for "PostgreSQL"
3. If not running, right-click and start it

### Option 4: Find Your PostgreSQL Password

If you forgot your password:

#### On macOS/Linux:
```bash
# Connect without password (local socket)
psql -U postgres

# If prompted for password, try empty password or 'postgres'
# Once connected, run:
\password postgres

# Enter new password twice
```

#### Find the postgres user password:
```bash
# The default is usually 'postgres'
# If that doesn't work, PostgreSQL may have been installed with empty password
# Try connecting with no password:
psql -U postgres -h localhost
```

### Option 5: Reset PostgreSQL Password

If you're still stuck:

#### On macOS (Homebrew):
```bash
# Stop PostgreSQL
brew services stop postgresql@15

# Reset password (this may require sudo)
sudo su - postgres
psql

# Then run:
\password postgres
# Enter new password

# Exit
\q
exit

# Start PostgreSQL again
brew services start postgresql@15
```

## Step-by-Step to Get Running

1. **Verify PostgreSQL is Running:**
   ```bash
   psql -h localhost -U postgres -c "SELECT 1"
   ```
   - If this works, PostgreSQL is running
   - If you get password error, note the password

2. **Update Connection String:**
   - Open `appsettings.Development.json`
   - Update password to match what works in step 1

3. **Run Application:**
   ```bash
   cd LibraryManagement.Presentation
   dotnet run
   ```

4. **Access Application:**
   ```
   https://localhost:5001
   ```

## Troubleshooting

### "psql: error: could not translate host name "localhost" to address"
- PostgreSQL service is not running
- Try: `brew services start postgresql@15` (macOS)

### "Password authentication failed" even after updating
1. Make sure you saved the file
2. Close and reopen terminal
3. Try the exact password you used to set up PostgreSQL

### "Database "LibraryManagement" does not exist"
- This is normal! The app will create it automatically
- Just make sure your password is correct

### Connection worked in psql but app still fails
1. Clean build: `dotnet clean && dotnet build`
2. The password might need to be in quotes if it has special characters:
   ```json
   "Password": "my@password123"
   ```

## Common PostgreSQL Passwords

Default installations typically use one of:
- `postgres` (most common)
- `` (empty password)
- `admin`
- `password`

## Creating Database Manually (Optional)

If you want to pre-create the database:

```bash
# Connect as postgres
psql -U postgres -h localhost

# Create database
CREATE DATABASE "LibraryManagement";

# Verify it was created
\l

# Exit
\q
```

## Next Steps After Fixing Connection

Once the connection works:

1. Run: `dotnet run`
2. The app will automatically:
   - Create all tables
   - Add seed data (admin user)
   - Add sample books and categories
3. Navigate to: `https://localhost:5001`
4. Login with:
   - Username: `admin`
   - Password: `Admin123!`

## If Still Having Issues

Run this diagnostic:

```bash
# Test connection with psql
psql -h localhost -U postgres -c "SELECT version();"

# Shows which version and confirms connection works
# Then update your appsettings accordingly
```

Good luck! Once the connection is fixed, everything should work smoothly.

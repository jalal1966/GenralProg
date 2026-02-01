# Installation and Setup Instructions

## 1. Install Required NuGet Packages

Run these commands in your project directory:

```bash
# BCrypt for secure password hashing
dotnet add package BCrypt.Net-Next

# Microsoft Extensions for Logging
dotnet add package Microsoft.Extensions.Logging
dotnet add package Microsoft.Extensions.Logging.Console
dotnet add package Microsoft.Extensions.Logging.Debug

# Microsoft Extensions for Configuration
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.Json

# Entity Framework Core (if not already installed)
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

## 2. Update Your .csproj File

Make sure your .csproj includes these package references:

```xml
<ItemGroup>
  <PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
  <PackageReference Include="Microsoft.Extensions.Configuration" Version="8.0.0" />
  <PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="8.0.0" />
  <PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
  <PackageReference Include="Microsoft.Extensions.Logging.Console" Version="8.0.0" />
  <PackageReference Include="Microsoft.Extensions.Logging.Debug" Version="8.0.0" />
</ItemGroup>
```

## 3. Copy Configuration File

Make sure `appsettings.json` is set to copy to output directory:

```xml
<ItemGroup>
  <None Update="appsettings.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

## 4. Update Database Connection String

Edit `appsettings.json` and update the connection string to match your SQL Server setup:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=NasserProgDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Common SQL Server names:
- Local SQL Server: `Server=.;` or `Server=localhost;`
- SQL Server Express: `Server=.\\SQLEXPRESS;`
- Named instance: `Server=YOUR_COMPUTER\\INSTANCE_NAME;`

## 5. Create Database Migration

Run these commands in Package Manager Console or terminal:

```bash
# Add initial migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

## 6. Project Structure

Your project should have this structure:

```
NasserProg/
├── Data/
│   └── ApplicationDbContext.cs
├── Forms/
│   └── Auth/
│       └── LoginForm.cs
├── Helpers/
│   └── PasswordHelper.cs
├── Models/
│   └── User.cs
├── Services/
│   └── AuthService.cs
├── Program.cs
├── appsettings.json
└── NasserProg.csproj
```

## 7. Default Admin Credentials

After running the application for the first time, a default admin user will be created:

- **Username:** admin
- **Password:** Admin@123456

**⚠️ IMPORTANT:** Change this password immediately after first login!

## 8. Password Requirements

All passwords must meet these requirements:
- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one digit
- At least one special character

## 9. Migration from Old SHA256 Hashes

If you have existing users with SHA256 hashes, you'll need to:

1. Force all users to reset their passwords, OR
2. Create a one-time migration script to clear password hashes and force password reset

**Option 1: Force Password Reset**

```sql
-- Run this SQL to clear all password hashes (users must reset)
UPDATE Users SET PasswordHash = NULL;
```

**Option 2: Create Password Reset Form**

Build a password reset feature where users can set a new password that will be hashed with BCrypt.

## 10. Testing the Application

1. Build the project: `dotnet build`
2. Run the application: `dotnet run`
3. Login with default admin credentials
4. Change the admin password immediately
5. Create new users through the admin interface

## 11. Troubleshooting

### Issue: "The provider for the source IServiceProvider doesn't support scopes"
**Solution:** Make sure you're using `provider.CreateScope()` when accessing scoped services.

### Issue: "A connection was successfully established with the server, but then an error occurred"
**Solution:** Add `TrustServerCertificate=True` to your connection string.

### Issue: "Cannot open database requested by the login"
**Solution:** Make sure SQL Server is running and the database name is correct. The database will be created automatically by migrations.

### Issue: BCrypt errors
**Solution:** Make sure you installed `BCrypt.Net-Next` package (not the older BCrypt.Net).

## 12. Security Best Practices

1. **Never commit appsettings.json with real credentials** - Use environment variables or Azure Key Vault in production
2. **Change default admin password** immediately after setup
3. **Use HTTPS** in production
4. **Implement account lockout** (already included in AuthService)
5. **Log security events** (already included in AuthService)
6. **Regular security audits** of user accounts
7. **Implement password expiration** if required by your security policy

## 13. Optional: Enable Detailed Logging

For debugging, you can enable detailed Entity Framework logging in `appsettings.json`:

```json
"Logging": {
  "LogLevel": {
    "Default": "Information",
    "Microsoft.EntityFrameworkCore": "Information"
  }
}
```

## 14. Production Deployment Checklist

- [ ] Change default admin password
- [ ] Update connection string with production credentials
- [ ] Move connection string to environment variables or Azure Key Vault
- [ ] Enable HTTPS
- [ ] Configure proper logging (file-based, not just console)
- [ ] Set up database backups
- [ ] Test all authentication flows
- [ ] Configure firewall rules
- [ ] Review and adjust password complexity requirements
- [ ] Set up monitoring and alerting

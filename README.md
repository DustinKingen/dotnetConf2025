# Rolling Your Own SSO: A Practical Guide with OpenIddict

As featured at [.NET Conf 2025](https://www.youtube.com/watch?v=q4NhguFDP5s)

## Overview

This repository contains the demo code that accompanies the conference session "Rolling Your Own SSO: A Practical Guide with OpenIddict." It showcases how to build a modern single sign-on (SSO) experience using OpenIddict, ASP.NET Core, and familiar web frameworks.

The solution is split into two independent demo scenarios:

- **Demo1** explores the fundamentals of configuring OpenIddict in a multi-project solution and handling authentication flows.
- **Demo2** evolves the scenario with additional services, migrations, and deployment considerations.

## Repository Structure

```
Demo1/
  Client/
  Velusia.Server/
Demo2/
  AuthServer/
  Client/
```

Each folder contains its own solution file (`*.sln`) so you can run the demos independently.

## Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/download) (or the version you prefer for the demos)
- SQL Server or SQLite (depending on the connection string you configure)
- Node.js 18+ if you plan to rebuild client-side assets

## Getting Started

1. Restore dependencies:
   ```bash
   dotnet restore Demo1/Demo1.sln
   dotnet restore Demo2/Demo2.sln
   ```
2. Apply migrations (if using the included EF Core contexts):
   ```bash
   dotnet ef database update --project Demo1/Velusia.Server
   dotnet ef database update --project Demo2/AuthServer
   ```
3. Run the desired demo:
   ```bash
   dotnet run --project Demo1/Velusia.Server
   dotnet run --project Demo1/Client
   ```
   or:
   ```bash
   dotnet run --project Demo2/AuthServer
   dotnet run --project Demo2/Client
   ```

## Key Concepts Highlighted

- Configuring OpenIddict for authorization and token endpoints
- Managing user consent and scopes
- Integrating ASP.NET Core Identity with custom user fields
- Handling SPA + API authentication flows
- Troubleshooting common SSO pitfalls

## Additional Resources

- [OpenIddict Documentation](https://documentation.openiddict.com/)
- [ASP.NET Core Identity Overview](https://learn.microsoft.com/aspnet/core/security/authentication/identity)
- [Entity Framework Core Migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations)
- [OpenIddict Samples Repository](https://github.com/openiddict/openiddict-samples)
- Presentation slides: [PowerPoint](dnc-OpenIddict.pptx) | [PDF](dnc-OpenIddict.pdf)

## Feedback & Contributions

Feedback is welcome! Open an issue or submit a pull request with improvements or questions.

## License

This repository is licensed under the [Apache License 2.0](LICENSE). See [NOTICE](NOTICE) for attribution details, including code derived from the [openiddict/openiddict-samples](https://github.com/openiddict/openiddict-samples) project.

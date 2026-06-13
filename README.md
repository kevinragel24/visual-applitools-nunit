[README.md](https://github.com/user-attachments/files/28912314/README.md)
# Enterprise C# NUnit Framework with Applitools Visual AI

A pure NUnit-based C# Selenium framework built for scale and explicitly integrated with **Applitools Eyes** for visual AI testing. 

## 🏗 Architecture
- **Applitools Manager:** Encapsulates `Eyes` lifecycle (Open, Check, Close) to keep tests clean.
- **Pure NUnit:** Uses `TestBase.cs` for setup and teardown of both `IWebDriver` and `Eyes`.
- **Driver Factory:** Manages localized and remote web drivers seamlessly.
- **Page Object Model:** Strict UI abstraction.

## 🚀 Setup
1. Open `src/Framework.Core/Configuration/appsettings.json`.
2. Insert your `Applitools:ApiKey`.
3. Run tests using `dotnet test src/Framework.Tests/Framework.Tests.csproj`.

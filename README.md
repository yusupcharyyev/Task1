# Task1 API

Basit bir .NET 9 Web API örneði. Katmanlý mimari (Domain, Application, Infrastructure, Api), EF Core ile veri eriþimi, DTO-Servis-Repository deseni ve Swagger dokümantasyonu içerir.

## Gereksinimler
- .NET SDK 9.0
- SQL Server (MSSQL)

## Konfigürasyon
- Baðlantý dizesi `src/Task1.Api/appsettings.json` dosyasýnda `ConnectionStrings:Default` anahtarý altýndadýr.

## Restore ve Build
```
dotnet restore
dotnet build
```

## Veritabaný Ýþlemleri
- Veritabanýný güncelleme:
```
dotnet ef database update \
  --project src/Task1.Infrastructure/Task1.Infrastructure.csproj \
  --startup-project src/Task1.Api/Task1.Api.csproj
```

## Çalýþtýrma
```
dotnet run --project src/Task1.Api/Task1.Api.csproj
```
- Swagger UI: `https://localhost:<port>/swagger`
- OpenAPI JSON: `https://localhost:<port>/openapi/v1.json`

## API Endpointleri
- POST `/api/products` — Ürün ekleme
- GET `/api/products` — Ürün listeleme
- GET `/api/products/{id}` — Ürün detay
- DELETE `/api/products/{id}` — Ürün silme

## Hata Yönetimi (Exception Handling)
- Global hata yakalama `UseExceptionHandler` ile yapýlandýrýlmýþtýr. Yakalanmayan hatalarda HTTP 500 döner.

## Notlar
- EF Core SQL Server saðlayýcýsý kullanýlýyor.
- DTO-Service-Repository yapýsý mevcuttur.
- Hýzlý test için `Program.cs` içinde `UseSqlServer` yerine `UseInMemoryDatabase` kullanabilirsiniz.

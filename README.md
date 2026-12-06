# Smart Queue API

## Layihə haqqında
Kiçik xidmət mərkəzi üçün sadə növbə idarəetmə API-sidir. Müştəri növbəyə əlavə olunur, növbəti müştəri çağırılır, növbədəki yeri göstərilir və növbədən silinə bilər.

## İstifadə olunan texnologiyalar
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core
- SQL Server
- Swagger (Swashbuckle)

## API endpoint-lər

| Metod | Endpoint | Təsvir |
|-------|----------|--------|
| POST | `/api/queue` | Yeni müştərini növbəyə əlavə edir (status: `Waiting`) |
| GET | `/api/queue` | Bütün gözləyən (`Waiting`) müştəriləri qaytarır |
| GET | `/api/queue/{id}` | Müştərinin məlumatını və növbədəki yerini qaytarır |
| POST | `/api/queue/next` | Növbəti müştərini çağırır (`Waiting` → `Serving`) |
| DELETE | `/api/queue/{id}` | Müştərini növbədən silir |

## Database
SQL Server istifadə olunur. İki cədvəl var:

- **Statuss**: `StatusId`, `StatusName`
- **Novbes**: `NovbeId`, `NovbeUserName`, `NovbeCreatedat`, `NovbeStatusId` (`Statuss`-a foreign key)

Statuslar:

| StatusId | StatusName |
|----------|------------|
| 1 | Waiting |
| 2 | Serving |
| 3 | Completed |

## Layihənin işə salınması

**Tələblər:** .NET 8 SDK, SQL Server (LocalDB və ya Express)

1. Repository-ni klonlayın:
   ```bash
   git clone https://github.com/<istifadəçi-adı>/<repo-adı>.git
   cd <repo-adı>
   ```
2. `appsettings.json`-da connection string-i dəyişin:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=Queue;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
3. Bazanı yaradın: `Database/script.sql` faylını SQL Server Management Studio-da icra edin. Skript cədvəlləri yaradır və statusları əlavə edir.
4. Layihəni işə salın:
   ```bash
   dotnet run
   ```
   (və ya Visual Studio-da F5)

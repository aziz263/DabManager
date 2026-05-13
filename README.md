# DabManager

DabManager is an ASP.NET Core MVC application for DAB/ATM management.

## What was added to match the subject

- ASP.NET Core Identity authentication.
- `Compte` table through Identity (`login`, password hash and role relation).
- Two roles: `Admin` and `User`.
- Login page and registration page.
- Admin-only CRUD for Banks, Accounts, DAB terminals and Transactions.
- User access to transaction consultation and search.
- Search transactions by label/type/account and date range.
- Dashboard statistics: banks, accounts, DAB terminals, transactions, total balance and average cash level.
- Data Annotations on domain models and Fluent API in `DabManagerDbContext`.
- SQLite database created automatically at startup.

## Demo accounts

| Role | Login | Password |
|---|---|---|
| Admin | `admin` | `Admin123!` |
| User | `user` | `User123!` |

New registrations are assigned to the `User` role automatically.

## Run

```bash
dotnet restore
dotnet run
```

Open the local URL shown by `dotnet run`, then sign in with one of the demo accounts.

If you previously ran an older version of the project, delete `dabmanager-singlerun.db` before starting so the new Identity tables are created.


## Swagger / microservices simples

Swagger est active dans cette version. Apres le lancement avec `dotnet run`, ouvrez :

- Interface MVC : `http://localhost:5200`
- Swagger API : `http://localhost:5200/swagger` ou `http://localhost:5200/swagger/index.html`

Endpoints API disponibles pour tester rapidement :

- `GET /api/DabMicroservice/health`
- `GET /api/DabMicroservice/statistics`
- `GET /api/DabMicroservice/transactions`
- `GET /api/DabMicroservice/dabs`
- `GET /api/statistics`
- `GET /api/audits`, `POST /api/audits`, `GET /api/audits/{id}`, `DELETE /api/audits/{id}`
- `GET /api/banks`, `POST /api/banks`, `GET /api/banks/{id}`, `PUT /api/banks/{id}`, `DELETE /api/banks/{id}`
- `GET /api/accounts`, `POST /api/accounts`, `GET /api/accounts/{id}`, `PUT /api/accounts/{id}`, `DELETE /api/accounts/{id}`
- `GET /api/cards`, `POST /api/cards`, `GET /api/cards/{id}`, `PUT /api/cards/{id}`, `DELETE /api/cards/{id}`
- `GET /api/dabs`, `POST /api/dabs`, `GET /api/dabs/{id}`, `PUT /api/dabs/{id}`, `DELETE /api/dabs/{id}`
- `GET /api/transactions`, `POST /api/transactions`, `GET /api/transactions/{id}`, `PUT /api/transactions/{id}`, `DELETE /api/transactions/{id}`
- `POST /api/auth/register`
- `POST /api/auth/login-check`

Si Swagger n'apparait pas, verifiez que l'application est bien lancee sur le port affiche par `dotnet run`.

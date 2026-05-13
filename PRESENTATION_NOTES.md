# Presentation Notes

## Project goal

The application implements a DAB/ATM management system based on the required class diagram and extra account management requirements.

## Authentication and roles

The application uses ASP.NET Core Identity. It contains a `Compte` table for application users and Identity role tables for authorization.

Seeded demo accounts:

- Admin: `admin` / `Admin123!`
- User: `user` / `User123!`

Newly registered users receive the `User` role automatically.

## Admin features

The administrator can access the dashboard and CRUD screens for:

- Banks
- Bank accounts
- DAB terminals
- Transactions

## User features

A simple user can:

- Register
- Log in
- Consult the transaction list
- Search transactions by date, label, type or account number

## Statistics

The dashboard displays:

- Total banks
- Total accounts
- Total DAB terminals
- Total transactions
- Total balance
- Average DAB cash level
- Latest transactions

## Data validation

The models contain Data Annotations such as `Required`, `StringLength`, `Range`, `EmailAddress` and `RegularExpression`. The DbContext also uses Fluent API for indexes, relationships, delete behavior and decimal precision.

## Storage

The database uses SQLite and is created automatically on application startup with seeded data.

## Microservices / Swagger tests

The project includes Swagger at `/swagger` for testing simple API endpoints:

- CRUD API for banks, accounts, cards, DAB terminals and transactions
- Audit log API
- Statistics API
- Authentication test API for registration and login check
- Search filters for transactions by date, label/type/account/DAB

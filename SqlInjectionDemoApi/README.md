# SQL Injection Demo API

ASP.NET Core Web API der demonstrerer SQL Injection samt sikre modforanstaltninger.

## Funktioner
- Sårbar vs. sikker SQL (Dapper)
- Parameterized queries
- Stored procedures
- SHA-256 password hashing
- Login logging
- Least privilege databasebruger

## Endpoints
- `/users/vuln`
- `/users/safe`
- `/users/safe-sp`
- `/users/login-vuln`
- `/users/login-safe`
- `/users/login-safe-sp`
- `/users/login-attempts`

## Formål
Vis forskellen mellem usikker og sikker databaseadgang i praksis.

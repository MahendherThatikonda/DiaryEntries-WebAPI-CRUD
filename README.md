# DiaryEntries Web API — CRUD

An ASP.NET Core Web API for managing diary entries, implementing full CRUD 
operations with Entity Framework Core and asynchronous database calls.

## Overview

A clean REST API built to practise ASP.NET Core Web API fundamentals — 
covering controller design, EF Core database interactions, async/await patterns, 
and standard HTTP response handling.

## Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/diaryentries | Get all diary entries |
| GET | /api/diaryentries/{id} | Get a single entry |
| POST | /api/diaryentries | Create a new entry |
| PUT | /api/diaryentries/{id} | Update an existing entry |
| DELETE | /api/diaryentries/{id} | Delete an entry |

## Tech Stack

| Component | Technology |
|---|---|
| Framework | ASP.NET Core Web API |
| Language | C# |
| ORM | Entity Framework Core |
| Database | SQL Server |
| IDE | Visual Studio |

## Key Concepts Demonstrated

- RESTful API design with ASP.NET Core controllers
- Entity Framework Core for database access
- Asynchronous operations with async/await
## Keywords: Web App, BackEnd
- Standard HTTP status code responses (200, 201, 404, etc.)
- Clean separation of models and controllers

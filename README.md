# TelcoCare – Customer Support & Incident Management System

TelcoCare is a backend customer support and incident management system developed using ASP.NET Core Web API, Entity Framework Core, and Microsoft SQL Server.

The system allows customers to submit support tickets and track their issues, while support agents can view customer tickets and manage their resolution status.

## Features

### Customer
- Customer registration and login
- Secure password hashing
- Session-based authentication
- Create support tickets
- View personal support tickets
- Retrieve individual ticket details

### Support Agent
- Support Agent login
- View all customer support tickets
- Update ticket status

## Technologies

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- Postman
- Git & GitHub

## Database Structure

The application uses two main database entities:

**Users**
- Id
- FullName
- Email
- PasswordHash
- PhoneNumber
- Role
- CreatedAt

**Tickets**
- Id
- CustomerId
- Title
- Description
- Category
- Status
- CreatedAt

## API Endpoints

### User Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/User` | Register a customer |
| POST | `/api/User/login` | Login |
| GET | `/api/User/me` | Get logged-in user |
| POST | `/api/User/logout` | Logout |

### Ticket Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Ticket` | Create a ticket |
| GET | `/api/Ticket/my-tickets` | View customer's tickets |
| GET | `/api/Ticket/{id}` | Get ticket details |
| GET | `/api/Ticket/all` | View all tickets (Agent) |
| PUT | `/api/Ticket/{id}/status` | Update ticket status (Agent) |

## Ticket Status

| Value | Status |
|---|---|
| 0 | Open |
| 1 | InProgress |
| 2 | Resolved |
| 3 | Closed |


## Authentication & Authorization

- Passwords are hashed before being stored.
- Session-based authentication is used to maintain logged-in users.
- Customer and Support Agent roles have different ticket access permissions.

## Testing

API functionality was tested using Postman, including customer registration, login, ticket creation, ticket retrieval, Support Agent ticket management, and role-based access restrictions.

## Future Improvements

- Ticket assignment
- Customer-agent communication
- Ticket priority management
- Frontend dashboard
- Admin management

---

# Obilet Programming Assignment – ASP.NET Core MVC

This project is a .NET 8 ASP.NET Core MVC application developed as part of the obilet.com programming assignment.  
The application consists of two pages:

1. **Index** – Search form for bus journeys  
2. **Journey Index** – Listing of available journeys  

The main goal of this project is to demonstrate clean backend-driven API integration, per-user session handling, and a simple but functional UI that matches the given wireframes.

---

## Architecture Overview

The application follows a classic MVC structure:

- **Controllers**: Handle routing and UI logic  
- **Services**: Encapsulate all obilet API communication  
- **Models/DTOs**: Represent request/response contracts  
- **Views**: Razor views with minimal JavaScript  
- **wwwroot**: Static assets (CSS, JS)  

All communication with the obilet API is done **server-side only**, as required.

---

## Why Server-Side API Integration?

The assignment explicitly states that no client-side requests should be made directly to the obilet API.

Therefore:

- All API calls are routed through the backend  
- This prevents exposing credentials  
- This avoids CORS and security issues  
- It allows centralized error handling and retries  

This also reflects real-world production practices.

---

## Per-User Session Handling

Obilet requires a unique `session-id` and `device-id` for each user.

To achieve this:

- ASP.NET Core **Session (ISession)** is used  
- When a user first visits the app, `GetSession` is called  
- The returned `session-id` and `device-id` are stored server-side  
- All subsequent obilet requests reuse this session  

If an API call fails, the session is cleared and recreated once.

This ensures:

- Each visitor has an isolated obilet session  
- No token mixing between users  
- Stateless client behavior  

---

## Why IHttpClientFactory?

All outbound HTTP calls use `IHttpClientFactory` and a typed client (`ObiletClient`).

Reasons:

- Prevents socket exhaustion  
- Centralized configuration  
- Easier testing and mocking  
- Clean separation of concerns  

This is the recommended approach for ASP.NET Core.

---

## Device Type Handling

The obilet API requires a `type` parameter when creating a session.

During testing, it was observed that:

- `type = 1`, `6`, and `7` all return successful responses  
- `getbuslocations` and `getbusjourneys` responses are identical  

For this reason:

- The device type is configurable via `appsettings.json`  
- Default value is set to `1` (as used in the provided Postman collection)  

This approach avoids hardcoding magic numbers and keeps the system flexible.

---

## Client-Side Persistence

The assignment requires that the last search values be stored on the client side.

This is implemented using `localStorage`.

Stored values:

- Last origin (id + name)  
- Last destination (id + name)  
- Last departure date  

When the user revisits the application:

- These values are restored  
- If invalid, defaults from the API are used  

This provides a better UX and matches the requirement exactly.

---

## Validations

### Client-Side

- Origin and destination must be different  
- Departure date must be today or later  

### Server-Side

- Same rules are validated again to ensure data integrity  

User-friendly error messages are shown.

---

## UI Approach

The UI is intentionally kept simple:

- Razor Views  
- Minimal CSS  
- Vanilla JavaScript (no frameworks)  

This avoids unnecessary complexity and keeps the focus on backend correctness and API integration.

---

## Pages

### Index Page

- Searchable origin & destination fields  
- Swap button  
- Date picker  
- Today / Tomorrow quick buttons  
- Search button  
- LocalStorage persistence  

### Journey Index Page

- Header: `Origin - Destination` + date  
- Journey cards  
- Price pill  
- Partner logos  
- Feature icons  
- Redirect button to obilet.com  

---

## Redirect to Obilet

Each journey includes a button that redirects the user to:

```
https://www.obilet.com/seferler/{originId}-{destinationId}/{date}/{journeyId}
```

This follows the pattern provided in the API documentation.

---

## Summary

This project demonstrates:

- Clean MVC structure  
- Proper API encapsulation  
- Per-user session handling  
- Backend-first design  
- Configuration-driven behavior  
- Simple and readable UI  

The focus is on correctness, maintainability, and real-world patterns rather than overengineering.

# dotnet-8-jwt-refresh-tokens-api

.NET 8.0 -JWT Authentication with Refresh Tokens

In this tutorial we'll go through an example of how to implement JWT (JSON Web Token) authentication with refresh tokens in a
.NET 8.0 (ASP.NET Core) API.

## Screen:

1. - ![1](./images/1.png)
2. - ![2](./images/2.png)
3. - ![3](./images/3.png)
4. - ![4](./images/4.png)
5. - ![5](./images/5.png)
6. - ![6](./images/6.png)
7. - ![7](./images/7.png)
8. - ![8](./images/8.png)
9. - ![9](./images/9.png)
10. - ![10](./images/10.png)
11. - ![11](./images/11.png)

## Authentication implementation overview

Authentication is implemented with JWT access tokens and refresh tokens. On successful authentication the API returns a
short lived JWT access token that expires after 15 minutes, and a refresh token that expires after 7 days in an HTTP Only cookie.
The JWT is used for accessing secure routes on the API and the refresh token is used for generating new JWT access tokens when (or just before) they expire.

HTTP Only cookies are used for refresh tokens to increase security because they are not accessible to client-side
javascript which prevents XSS (cross site scripting) attacks, and refresh tokens only have access to generate new
JWT tokens (via the /users/refresh-token route) which prevents them from being used in CSRF (cross site request forgery) attacks.

## ASP.NET Core API endpoints

The example .NET API has the following endpoints/routes to demonstrate authenticating with JWT, refreshing and revoking tokens, and accessing secure routes:

1. - /users/authenticate - public route that accepts POST requests containing a username and password in the body. On success a JWT access token is returned with basic user details, and an HTTP Only cookie containing a refresh token.
2. - /users/refresh-token - secure route that accepts POST requests containing a cookie with a refresh token. On success a new JWT access token is returned with basic user details, and an HTTP Only cookie containing a new refresh token (see refresh token rotation just below for an explanation).
3. - /users/revoke-token - secure route that accepts POST requests containing a refresh token either in the request body or in a cookie, if both are present priority is given to the request body. On success the token is revoked and can no longer be used to generate new JWT access tokens.
4. - /users - secure route that accepts GET requests and returns a list of all the users in the application.
5. - /users/{id} - secure route that accepts GET requests and returns the details of the user with the specified id.
4. - /users/{id}/refresh-tokens - secure route that accepts GET requests and returns a list of all refresh tokens (active and revoked) of the user with the specified id.

## Refresh token rotation

Each time a refresh token is used to generate a new JWT token (via the /users/refresh-token route),
the refresh token is revoked and replaced by a new refresh token. This technique is known as Refresh
Token Rotation and increases security by reducing the lifetime of refresh tokens, which makes it less likely
that a compromised token will be valid (or valid for long). When a refresh token is rotated the new token is saved
in the ReplacedByToken field of the revoked token to create an audit trail in the database.

Revoked and expired refresh token records are kept in the database for the number of days set in the RefreshTokenTTL
property in the appsettings.json file. The default is 2 days, after which old inactive tokens are deleted by the
user service in the Authenticate() and RefreshToken() methods.

## Revoked token reuse detection

If an attempt is made to generate a new JWT token using a revoked refresh token, the API treats this as a potentially malicious user
with a stolen (revoked) refresh token, or a valid user attempting to access the system after their token has been revoked by a malicious
user with a stolen (active) refresh token. In either case the API revokes all descendant tokens because the token and its descendants
were likely created on the same device which may have been compromised. The reason revoked is recorded as "Attempted reuse of revoked
ancestor token" so the user can see it in the database or via the /users/{id}/refresh-tokens route.

## EF Core InMemory database for testing

To keep the api code as simple as possible, it's configured to use the EF Core InMemory database provider which allows
Entity Framework Core to create and connect to an in-memory database rather than you having to install a real db server. A test user is automatically created on startup in the <code>Program.cs</code> file.

## Tools required to run the .NET 8.0 JWT Example Locally

1. - [.NET SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) - includes the .NET runtime and command line tools
2. - [Visual Studio Code](https://code.visualstudio.com/download) - code editor that runs on Windows, Mac and Linux
3. - [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) extension for Visual Studio Code - adds support to VS Code for developing .NET applications

Choose one the next three:

4. - [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension for Visual Studio Code - adds support to VS Code for sending http requests
5. - [Bruno](https://www.usebruno.com/downloads) - third party software used to send http requests and API testing
6. - [Bruno](https://marketplace.visualstudio.com/items?itemName=bruno-api-client.bruno) extension for Visual Studio Code - adds support to VS Code for sending http requests

## Getting Started

To get started with this project, follow these steps:

1. **Clone the project:**

   ```bash
   git clone https://github.com/sambabhouria/
   ```

2. **Navigate to the project directory:**

   ```bash
   cd in the project folder
   ```

3. **Install the required .NET SDK:**

   - Ensure you have the .NET SDK installed. You can download it from [here](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).

4. **Run the project locally:**
   ```bash
   dotnet run
   ```
5. **Send http requests to the api**

   - Open the [jw-refresh-tokens-api.http](src\jw-refresh-tokens-api\jw-refresh-tokens-api.http) file and test the requests or use one of Bruno's options.

## Prerequisites

- .NET SDK
- A code editor like Visual Studio Code

## Additional Resources

- [Official .NET Documentation](https://docs.microsoft.com/en-us/dotnet/)

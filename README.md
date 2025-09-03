# IO.Swagger - Math Operations API (ASP.NET Core)

API to perform basic math operations on two numbers using a POST request.

## OpenAPI (Swagger) Spec

- Spec file: `openapi.yaml`
- Designed on SwaggerHub and used to generate the server stub via Swagger Codegen.
- The running service does not host Swagger UI (by design for this project).

## SwaggerHub & Codegen

- SwaggerHub API: https://app.swaggerhub.com/apis/<your-org-or-user>/MathOperationsAPI/1.0.0
  - Export the OpenAPI YAML and update `openapi.yaml` in this repo.
- Generate server stub (Swagger Codegen CLI):
  - With Docker:
    - `docker run --rm -v "${PWD}:/local" swaggerapi/swagger-codegen-cli-v3 generate -i /local/openapi.yaml -l aspnetcore -o /local/generated`
  - With Java JAR:
    - `java -jar swagger-codegen-cli.jar generate -i openapi.yaml -l aspnetcore -o ./generated`
  - Then copy needed controllers/models/startup into `src/IO.Swagger/` and update target framework to `net8.0` as done here.

## Run locally

- macOS/Linux: `sh build.sh`
- Windows: `build.bat`
- Start the app: `dotnet run -p src/IO.Swagger/IO.Swagger.csproj --launch-profile web`
 

## Authentication (JWT Bearer)

The API is protected by JWT (Bearer). Use the built‑in token endpoint to obtain a token for local testing.

- Issue token (no auth required):
  - POST `/bareltech/MathOperationsAPI/1.0.0/auth/token`
  - Body: `{ "username": "alice", "ttlSeconds": 3600 }`
  - Response: `{ "access_token": "...", "token_type": "Bearer", "expires_in": 3600 }`

 

## CORS and HSTS

- CORS: Allowed origins are configured under `Cors:AllowedOrigins` in `src/IO.Swagger/appsettings.json` (default allows `http(s)://localhost:3000`). Add your frontend origins here for browser access.
- HSTS: Enabled in production with preload and includeSubDomains. Excluded for localhost. Ensure HTTPS is correctly configured before deploying.

## Calculate endpoint

- Path: `POST /bareltech/MathOperationsAPI/1.0.0/calculate`
- Headers:
  - `Authorization: Bearer <access_token>`
  - `operation: add | sub | mul | div`
- Body:
  - JSON: `{ "a": number, "b": number }`
- Example:
  ```
  curl -X POST \
    'https://localhost:5001/bareltech/MathOperationsAPI/1.0.0/calculate' \
    -H 'Content-Type: application/json' \
    -H 'Authorization: Bearer <ACCESS_TOKEN>' \
    -H 'operation: add' \
    -d '{"a":3,"b":4}'
  ```

## Run with Docker

Build the image at the project root and run it on port 8080:

```
# From the project root
docker build -t math-operations-api .

# Run with environment overrides (change Jwt__Key!)
docker run --rm -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e Jwt__Issuer=MathOptionsAPI \
  -e Jwt__Audience=MathOptionsAPIClients \
  -e Jwt__Key=CHANGE_ME_SUPER_SECRET_KEY_32_CHARS_MIN \
  math-operations-api
```

Example usage (inside container mapping 8080):

```
# Get token
curl -s -X POST http://localhost:8080/bareltech/MathOperationsAPI/1.0.0/auth/token \
  -H 'Content-Type: application/json' \
  -d '{"username":"alice","ttlSeconds":3600}'

# Calculate (replace ACCESS with the token's access_token value)
curl -s -X POST http://localhost:8080/bareltech/MathOperationsAPI/1.0.0/calculate \
  -H 'Content-Type: application/json' \
  -H "Authorization: Bearer ACCESS" \
  -H 'operation: add' \
  -d '{"a":3,"b":4}'
```

## Run with Docker Compose

Build and run using docker-compose (maps port 8080):

```
docker compose up --build
```

Environment variables are defined in `docker-compose.yml` (edit `Jwt__Key` before running) or use a `.env` file.

Service is available at `http://localhost:8080`.

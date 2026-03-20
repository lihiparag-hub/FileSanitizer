# File Sanitizer Microservice

A REST API microservice that detects file formats, sanitizes malicious content, and returns the sanitized file. Currently supports only the **ABC** file format.

## Run with Docker

```bash
cd FileSanitizer.Api
docker build -t file-sanitizer .
docker run -p 8080:8080 file-sanitizer
```

Open http://localhost:8080/swagger to test.

## Run without Docker

```bash
cd FileSanitizer.Api
dotnet run
```

Open http://localhost:5119/swagger to test.

## Run Tests

```bash
dotnet test
```

## Test Files

Two sample `.abc` files are included in `FileSanitizer.Api/`:

- **MyFile.abc** — a benign file 
- **MyVirus.abc** — a malicious file 

You can upload them on Swagger Ui to see the sanitizer in action.

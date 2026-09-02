# API testing

## Development token

```bash
curl -k -X POST https://localhost:7002/api/dev/token -H "Content-Type: application/json" -d '{"username":"apitest@hospital.local","password":"ApiTest@123456"}'
```

Copy `accessToken` from the response and send it as `Authorization: Bearer <TOKEN>`:

```bash
curl -k -H "Authorization: Bearer <TOKEN>" https://localhost:7002/api/v1/auth/me
```

The token endpoint is mapped only in Development. In Swagger, open https://localhost:7002/swagger, select **Authorize**, choose `hospital.api`, and log in through IdentityServer. The public PKCE client is `hospital-swagger`.

Import the files in `docs/postman/`; the token request stores `accessToken` automatically. HTTP 401 means no valid authentication token. HTTP 403 means the token is valid but its roles do not satisfy the endpoint policy.

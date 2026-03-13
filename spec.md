# spec.md — YovPay API

## Visión general

API REST en .NET 8 que simula un gateway de procesamiento de pagos. Diseñada para demostrar patrones de producción en sistemas financieros: autenticación JWT, idempotencia, trazabilidad y manejo estructurado de errores.

No conecta a bancos reales. Su propósito es ser un proyecto de portafolio técnico creíble para clientes fintech y bancarios.

---

## Stack tecnológico

- **Framework:** .NET 8 / ASP.NET Core Web API
- **Base de datos:** SQLite (via Entity Framework Core) — sin dependencias externas para facilitar evaluación
- **Autenticación:** JWT Bearer tokens
- **Testing:** xUnit + FluentAssertions
- **CI/CD:** GitHub Actions
- **Documentación:** Swagger / OpenAPI (auto-generado)

---

## Estructura de carpetas

```
YovPay/
├── src/
│   └── YovPay.Api/
│       ├── Controllers/
│       ├── Services/
│       ├── Repositories/
│       ├── Models/
│       ├── DTOs/
│       ├── Middleware/
│       └── Program.cs
├── tests/
│   └── YovPay.Tests/
├── .github/
│   └── workflows/
│       └── ci.yml
├── AGENT.md
├── spec.md
└── README.md
```

---

## Entidades del dominio

### Payment

```
Id            : Guid         — identificador único
IdempotencyKey: string       — clave de idempotencia provista por el cliente
Amount        : decimal      — monto del pago (mayor a 0)
Currency      : string       — código ISO 4217 (USD, GTQ, etc.)
Status        : enum         — Pending | Approved | Declined | Refunded
Description   : string?      — descripción opcional
CreatedAt     : DateTime     — fecha de creación (UTC)
UpdatedAt     : DateTime     — última actualización (UTC)
```

### User (para autenticación)

```
Id       : Guid
Username : string
Password : string  — almacenado como hash (bcrypt)
Role     : string  — Admin | Merchant
```

---

## Endpoints

### Auth

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/auth/token` | Genera JWT a partir de username/password |

**Request `POST /auth/token`:**
```json
{
  "username": "merchant1",
  "password": "secret123"
}
```

**Response 200:**
```json
{
  "token": "eyJ...",
  "expiresAt": "2025-01-01T12:00:00Z"
}
```

---

### Payments

Todos los endpoints requieren `Authorization: Bearer {token}`.

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/payments` | Crear un nuevo pago |
| GET | `/payments/{id}` | Consultar estado de un pago |
| GET | `/payments` | Listar pagos (con paginación) |
| POST | `/payments/{id}/refund` | Solicitar reembolso de un pago |

**Request `POST /payments`:**
```json
{
  "idempotencyKey": "uuid-único-por-intento",
  "amount": 150.00,
  "currency": "USD",
  "description": "Pago de suscripción mensual"
}
```

**Response 201:**
```json
{
  "id": "guid",
  "status": "Approved",
  "amount": 150.00,
  "currency": "USD",
  "createdAt": "2025-01-01T10:00:00Z"
}
```

**Request `POST /payments/{id}/refund`:**
- Sin body. Solo requiere que el pago exista y tenga status `Approved`.

---

### Health

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/health` | Estado de la API (sin autenticación) |

**Response 200:**
```json
{
  "status": "healthy",
  "timestamp": "2025-01-01T10:00:00Z"
}
```

---

## Reglas de negocio

1. **Idempotencia:** Si se recibe un `POST /payments` con un `idempotencyKey` ya existente, se retorna el pago original sin crear uno nuevo. HTTP 200 en vez de 201.
2. **Monto positivo:** `amount` debe ser mayor a 0. Si no, retornar 400 con mensaje descriptivo.
3. **Moneda válida:** `currency` debe ser un código ISO 4217 de 3 letras mayúsculas.
4. **Reembolso solo de aprobados:** Solo se puede reembolsar un pago con status `Approved`. Cualquier otro estado retorna 422.
5. **Simulación de aprobación:** El 90% de los pagos se aprueban automáticamente. El 10% se declina aleatoriamente (simula respuesta de procesador externo).

---

## Manejo de errores

Todos los errores retornan este formato:

```json
{
  "error": {
    "code": "INVALID_AMOUNT",
    "message": "El monto debe ser mayor a 0."
  }
}
```

Códigos de error definidos:

| Code | HTTP | Descripción |
|------|------|-------------|
| `INVALID_AMOUNT` | 400 | Monto inválido |
| `INVALID_CURRENCY` | 400 | Moneda no reconocida |
| `PAYMENT_NOT_FOUND` | 404 | Pago no encontrado |
| `PAYMENT_NOT_REFUNDABLE` | 422 | El pago no puede reembolsarse |
| `UNAUTHORIZED` | 401 | Token inválido o expirado |
| `DUPLICATE_REQUEST` | 200 | Idempotencia: pago ya procesado |

---

## Seguridad

- Passwords almacenados con bcrypt (nunca en texto plano)
- JWT con expiración de 1 hora
- Todos los endpoints de `/payments` requieren token válido
- Cabeceras de seguridad en respuestas: `X-Content-Type-Options`, `X-Frame-Options`
- No exponer stack traces en producción

---

## Testing

Cobertura mínima esperada para los siguientes escenarios:

- `POST /payments` con datos válidos → 201
- `POST /payments` con idempotencyKey duplicado → 200 con pago original
- `POST /payments` con monto negativo → 400
- `POST /payments` con moneda inválida → 400
- `POST /payments/{id}/refund` de pago aprobado → 200
- `POST /payments/{id}/refund` de pago no aprobado → 422
- `GET /payments/{id}` con id inexistente → 404
- `GET /payments` sin token → 401

---

## Criterios de completitud

El proyecto se considera completo cuando:

- [ ] Todos los endpoints responden según esta spec
- [ ] Todos los tests definidos pasan
- [ ] GitHub Actions ejecuta el pipeline en cada PR sin errores
- [ ] Swagger disponible en `/swagger`
- [ ] README con instrucciones para correr el proyecto localmente

---

## Lo que está fuera de alcance

- Conexión a procesadores de pago reales (Visa, Mastercard, etc.)
- Multi-tenancy
- Webhooks
- Panel de administración
- Deploy en la nube

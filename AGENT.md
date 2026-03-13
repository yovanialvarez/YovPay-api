# AGENT.md — YovPay API

## Qué es este proyecto

API REST en .NET 8 que simula un gateway de procesamiento de pagos.
Es un proyecto de portafolio técnico. No conecta a procesadores reales.
La spec completa está en `spec.md` — léela antes de cualquier tarea.

---

## Stack

- .NET 8 / ASP.NET Core Web API
- SQLite + Entity Framework Core
- JWT Bearer para autenticación
- xUnit + FluentAssertions para tests
- GitHub Actions para CI/CD
- Swagger / OpenAPI (auto-generado)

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

## Convenciones de código

- Idioma del código: inglés (variables, métodos, clases)
- Idioma de comentarios y commits: español
- Nomenclatura: PascalCase para clases y métodos, camelCase para variables
- Un archivo por clase — sin excepciones
- Los DTOs van en `/DTOs`, nunca exponer las entidades del dominio directamente
- Inyección de dependencias en `Program.cs` — sin service locator
- Nunca usar `var` cuando el tipo no es obvio en la misma línea

---

## Patrones obligatorios

- **Repository pattern:** toda consulta a la BD pasa por un repositorio, nunca desde el controller
- **Service layer:** la lógica de negocio vive en servicios, los controllers solo orquestan
- **DTOs en entrada y salida:** nunca exponer modelos de dominio en la API
- **Respuesta de error unificada:** siempre usar el formato `{ "error": { "code": "...", "message": "..." } }`
- **Idempotencia:** verificar `idempotencyKey` antes de procesar cualquier pago nuevo

---

## Prohibiciones

- ❌ No hacer push directo a `main` — todo entra vía Pull Request
- ❌ No almacenar passwords en texto plano — siempre bcrypt
- ❌ No exponer stack traces en respuestas de error
- ❌ No poner lógica de negocio en controllers
- ❌ No crear migraciones sin revisar que no rompen datos existentes
- ❌ No agregar dependencias externas sin justificación en el PR

---

## Seguridad (obligatorio en cada cambio)

- JWT con expiración de 1 hora
- Cabeceras: `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`
- Todos los endpoints de `/payments` requieren token válido
- `/health` y `/swagger` son públicos

---

## Testing

- Todo nuevo endpoint necesita al menos un test en `YovPay.Tests`
- Los escenarios mínimos están definidos en `spec.md` (sección Testing)
- Nombrar los tests así: `MetodoQueTestea_Escenario_ResultadoEsperado`
  - Ejemplo: `CreatePayment_WithNegativeAmount_Returns400`
- No mockear la base de datos — usar SQLite in-memory en tests

---

## Flujo de trabajo

1. Leer `spec.md` completa antes de empezar cualquier tarea
2. Crear rama desde `main` con nombre descriptivo (`feature/`, `fix/`, `chore/`)
3. Implementar el cambio con tests incluidos
4. Verificar que el pipeline de GitHub Actions pasa
5. Abrir Pull Request hacia `main`

---

## Commits

Formato: `tipo: descripción en español`

Tipos válidos: `feat`, `fix`, `test`, `chore`, `docs`, `refactor`

Ejemplos:
- `feat: agregar endpoint POST /payments`
- `fix: corregir validación de moneda inválida`
- `test: agregar casos edge para idempotencia`

---

## Criterios de completitud

El proyecto está completo cuando todos los ítems de `spec.md` (sección Criterios de completitud) están marcados. No antes.

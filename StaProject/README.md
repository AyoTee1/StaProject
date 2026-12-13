# DummyJSON API Test Automation Framework

BDD API test framework written in C# for the Senior Test Analyst coding challenge, targeting the public
[DummyJSON](https://dummyjson.com/docs) API. Nine scenarios cover Auth, Users, Products and Carts, each written in
Gherkin and mapped one-to-one to the exercises in the brief.

## Stack

| Concern | Choice |
|---|---|
| Language / runtime | C# on .NET 8+ |
| BDD | Reqnroll (Gherkin) |
| Test runner / assertions | NUnit 4 |
| HTTP client | RestSharp |
| Reporting | ExtentReports (HTML) |
| Configuration | `appsettings.json` + environment variable overrides |

## Running the tests

```bash
dotnet restore
dotnet test

# a single feature
dotnet test --filter "FullyQualifiedName~CartFeature"
```

- The HTML report is written to `TestReports/ExtentReport_<timestamp>.html` (inside the project folder).
- `BaseUrl` and `TimeoutSeconds` live in `appsettings.json`. Override them with environment variables using the
  `API_` prefix, e.g. `API_BaseUrl=https://dummyjson.com/`.

## Scenarios

| # | Feature | Scenario |
|---|---|---|
| 1a | Auth | Authenticate and store the access token |
| 1b | Auth | Validate id, first name and last name of the current user (`/auth/me`) |
| 2a | Users | Count users with red hair and cross-check against the server-side filter |
| 2b | Users | Add a user with name, age, gender, hair colour/type and a full address |
| 3a | Products | Validate the price of iPhone 13 Pro |
| 3b | Products | Retrieve the 15th product via pagination, returning only that product |
| 3c | Products | Update the title of product 121 |
| 4a | Cart | Add 5 products and validate the total discounted percentage |
| 4b | Cart | Delete a cart |

## Project structure

| Folder | Responsibility |
|---|---|
| `Features/` | Gherkin scenarios. Business language only, no HTTP or JSON detail |
| `StepDefinitions/` | Thin glue: build input, call a service, assert on the result |
| `Services/` | One class per resource (`AuthApi`, `UsersApi`, `ProductsApi`, `CartsApi`). All endpoint knowledge lives here |
| `Api/` | `ApiClient` (RestSharp wrapper, bearer token handling, JSON serialisation) and the `ApiService` base class |
| `Models/` | Typed request and response models |
| `Hooks/` | Reqnroll hooks: DI registration, report nodes, failure diagnostics |
| `Utilities/` | Settings, scenario context keys, report manager |

## Design decisions

**Layering.** Step definitions never build HTTP requests. They call a service, and the service owns the endpoint, query
parameters and parsing. If an endpoint changes, one file changes and the Gherkin is untouched.

**Typed models over JSON paths.** Responses are deserialised into models, so assertions are compile-checked and read
like the requirement (`user.Hair.Color`) instead of string paths.

**Scenario isolation.** Each scenario gets its own `ApiClient` from Reqnroll's DI container. State such as the token,
the last response and parsed results is passed through `ScenarioContext` using constants from `ContextKeys`, so there
is no shared mutable state between scenarios. Once a token is stored, `ApiClient` attaches it to every later request.

**One serialiser configuration.** `ApiClient` serialises request bodies and deserialises responses with the same
`System.Text.Json` options (web defaults, nulls omitted on write). Omitting nulls means a request such as "add user"
sends only the fields the test actually set, and never a default `id: 0`.

**Handling a stateless mock API.** DummyJSON simulates writes and never persists them, so no test reads back data it
wrote. Write scenarios assert on the request structure, the status code (201 for creates, 200 for updates and deletes)
and the echoed response payload, as the brief advises.

**Red-hair users: two independent sources.** The scenario retrieves the full dataset (`/users?limit=0`) and counts red
hair with LINQ. A separate `When` step then calls the server-side filter (`/users/filter?key=hair.color&value=Red`).
The `Then` step only asserts, and requires both counts to agree. The status code of each call is checked
independently. Keeping the filter call in a `When` means no `Then` step performs an action.

**Pagination.** The 15th product is requested as `limit=1&skip=14&select=id,title,price`. The test checks that exactly
one product is returned and that its id, title and price match.

**Discounted percentage.** The cart response exposes a cart-level `total` and `discountedTotal` plus a per-line
`discountPercentage` and `discountedTotal`. The brief distinguishes the discount *percentage* from the discount *amount*,
so the test derives the percentage from the cart totals, then verifies it against an independent calculation: the
total-weighted average of the line discount percentages. It also checks that the line totals sum to the cart totals and
that each line's discounted total matches its own percentage. Small tolerances allow for the API's rounding.

**Failure diagnostics.** When a scenario fails, an `[AfterScenario]` hook writes the last request URL, status and
response body to the test output. The Extent report also records each step with its pass or fail state.

## Assumptions and trade-offs

- **Fail-fast service calls.** Services raise an error on a non-2xx response, so a failing call surfaces immediately in
  the step that made it. The shared status-code step still asserts the exact expected code, which matters for 200
  versus 201.
- **Sequential execution.** The Extent report manager holds static state, so the suite is designed to run sequentially.
  Running in parallel would require storing the report node per scenario instead.
- **Public demo credentials.** The login credentials in the feature files are DummyJSON's documented demo account,
  not secrets. For a real system they would come from secure configuration.
- **Dataset-dependent expectations.** Expected values such as the iPhone 13 Pro price and the 15th product's title
  rely on DummyJSON's fixed seed data. That is deliberate for a public mock API, but these assertions would need to
  move to test data setup against a real service.

## What I would add next

- Negative-path coverage: invalid login (400), missing or expired token (401/403), unknown ids (404), malformed bodies.
- JSON schema validation of responses to catch contract drift.
- A CI pipeline (build, run, publish the HTML report as an artefact).
- Per-scenario report nodes so the suite can run in parallel.
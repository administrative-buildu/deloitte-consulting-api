# Deloitte Consulting API — BuildU starter (Backend / .NET Core)

This is your starting codebase for the Deloitte backend track on BuildU.
It's a small ASP.NET Core API with three known gaps — each one matches a
real BuildU ticket.

> **Verified:** `dotnet build` compiles cleanly and `dotnet test` (from
> `Tests/`) runs all three tests in `CartServiceTests` — one passes, and the
> two described below fail on purpose against the unfixed starter code.

## Running it locally
```bash
dotnet run
```

## Running the tests
```bash
cd Tests
dotnet test
```
`MultipleQuantityItem` and `DiscountAppliedAfterQuantity` in
`CartServiceTests.cs` are written to **fail on purpose** against the starter
code — that's the bug the "total is sometimes wrong" ticket asks you to fix.

## Ticket → code map
| BuildU ticket | File |
|---|---|
| Write a spec: add rate limiting to the login endpoint | `Controllers/LoginController.cs` |
| Bug triage: total is sometimes wrong | `Services/CartService.cs` (+ `Tests/CartServiceTests.cs`) |
| Write a spec: add search to the product catalog | `Controllers/CatalogController.cs` |

## Workflow
1. Pick a ticket on your BuildU board.
2. Create a branch: `git checkout -b ticket/<name>`.
3. Implement the change in the relevant file above.
4. Open a PR against `main` in **your own copy of this repo**. In the PR
   description, cover the goal, your approach, edge cases you handled, and
   any risks/tradeoffs — that's what gets graded alongside the code itself.
5. Paste the PR URL into BuildU when you submit the ticket.
6. Once it passes review, **merge your own PR into `main`** before starting
   the next ticket, so later tickets build on the updated code.

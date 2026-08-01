# ShoppingChallenge Refactor Tracker

Branch: `feature/shopping-challenge-refactor`

## Exercise

Per the repo's `README.md`: "Please ONLY do the ShoppingChallenge" — `PirateSpeak` and `FamilyTree` are out of scope for this effort.

Original problem statement, from the top-of-file comment in `ShoppingChallenge.cs`:

> Even though the program runs and generates correct result, we consider the code to be bad. For example, if we want to expand the Christmas discount to January or if we want to introduce a first responder discount, the code can get really messy. We ask you to refactor the code so that it's easier to apply new changes to it.

`GroceryStoreCheckoutCalculator.Calculate` is a nested `if`/`else if` chain keyed on `item.Category` (`"Christmas"`, `"Food"`, `""`, other). We're refactoring it into a **Strategy pattern keyed on category**, built strictly via **TDD** (tests before implementation).

## Design decisions

- Test framework: **xUnit**.
- Target framework: **net8.0** (only SDK installed locally; sibling projects' `netcoreapp3.1` is EOL and doesn't need matching since this is a new isolated project).
- `ShoppingChallenge.cs` moved (`git mv`) into a new project, then split; loose root file removed.
- New projects (`CodingChallenge.Shopping`, `CodingChallenge.Shopping.Tests`) registered in `CodingChallenge.sln` via `dotnet sln add`.
- **`IPricingStrategy.CalculatePrice(CartItem item, DateTime checkoutDate)`** — per-item, not per-cart.
- Strategies: `ChristmasPricingStrategy`, `FoodPricingStrategy`, `DefaultPricingStrategy` (unrecognized categories AND `null`).
- **Behavior change (intentional):** empty-string category (`Category == ""`) now throws `ArgumentException`, instead of the original's silent no-op (flagged by its own "oh no! this should not happen!" comment). Not characterization-tested against old behavior.
- **Behavior preserved:** unrecognized category and `null` category both fall back to `DefaultPricingStrategy` (full `Price * Quantity`, no discount) — matches the original's catch-all `else`. `null == ""` is `false` in C#, so these must stay distinct from the empty-string case.

## Progress log

- [x] **Phase 0 — Scaffolding**: create branch; `dotnet new console`/`dotnet new xunit` for `CodingChallenge.Shopping` / `CodingChallenge.Shopping.Tests`; `dotnet sln add` both; `ProjectReference` from Tests to main; `git mv ShoppingChallenge.cs` into the new project verbatim; confirm build/run unchanged; commit.
  - Commits: `1c87e0b` (CLAUDE.md + file move), `cc7478d` (project scaffolding)
  - Verified `dotnet run --project CodingChallenge.Shopping` output unchanged (348.90/34.890/74.5483/67.09347)
- [x] **Phase 1 — Characterization tests** (safety net, written before any strategy code exists, against the still-monolithic just-moved code):
  - [x] Main() demo scenarios (Christmas cart pre/post-Christmas; Food cart normal/senior-hour)
  - [x] Christmas tier boundaries: Dec 14/15/25/26, plus a non-December month
  - [x] Food senior-hour boundaries: hour 6/7/8/9
  - [x] Unrecognized-category fallback (full price)
  - [x] Null-category fallback (full price)
  - [x] Weight-takes-precedence-over-Quantity when both set on a Food item
  - [x] Empty cart list → `0m`
  - [x] Case sensitivity (`"christmas"` lowercase falls to default)
  - Commit: `85606b3` — 17 tests, all green, in `GroceryStoreCheckoutCalculatorCharacterizationTests.cs`
- [ ] **Phase 2 — Build strategies test-first** (red → green → refactor, one at a time):
  - [ ] `DefaultPricingStrategy` (+ `IPricingStrategy` interface) — **in progress**
  - [ ] `FoodPricingStrategy`
  - [ ] `ChristmasPricingStrategy`
  - [ ] `PricingStrategyFactory` (incl. empty-string → `ArgumentException` test)
  - [ ] `GroceryStoreCheckoutCalculator` rewritten to delegate (tested with fakes)
- [ ] **Phase 3 — Wire together & verify parity**: replace `Calculate`'s body; re-run Phase 1 characterization tests unchanged (must pass); delete dead conditional chain; split ported file into `CartItem.cs`/`Program.cs`/`GroceryStoreCheckoutCalculator.cs`; manual `dotnet run` output comparison.

### Session breaks

Paused after Phase 1 completed (all committed, working tree clean at that point). Resume at Phase 2, starting with `DefaultPricingStrategy`.

## Verification commands

- `dotnet test` — run the xUnit suite
- `dotnet build` — confirm the whole solution still builds
- `dotnet run --project CodingChallenge.Shopping` — manually compare console output to pre-refactor run

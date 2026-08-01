# ShoppingChallenge Refactor Tracker

Branch: `feature/shopping-challenge-refactor` (merged via PR #1). Phase 4 below is being done on `bug/handle-missing-category-exception`, off `master`.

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
- Strategies: `ChristmasPricingStrategy`, `FoodPricingStrategy`, `DefaultPricingStrategy` (unrecognized, non-null, non-empty categories only).
- **Behavior change (intentional):** `PricingStrategyFactory.GetStrategy` throws `ArgumentException` for both the empty-string category (`Category == ""`) and `null` category, instead of the original's silent no-op for `""` (flagged by its own "oh no! this should not happen!" comment) and its catch-all-`else` full-price fallback for `null`. Treating the two as equally invalid — rather than preserving `null`'s old fallback behavior just because the original didn't special-case it — closes what was judged an oversight in the original code. Not characterization-tested against old behavior for either case.
- **Behavior preserved:** unrecognized-but-non-null-non-empty category still falls back to `DefaultPricingStrategy` (full `Price * Quantity`, no discount) — matches the original's catch-all `else`.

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
- [x] **Phase 2 — Build strategies test-first** (red → green → refactor, one at a time):
  - [x] `DefaultPricingStrategy` (+ `IPricingStrategy` interface)
  - [x] `FoodPricingStrategy`
  - [x] `ChristmasPricingStrategy`
  - [x] `PricingStrategyFactory` (empty-string AND `null` → `ArgumentException`)
  - [x] `GroceryStoreCheckoutCalculator` rewritten to delegate (tested with fakes via extracted `IPricingStrategyFactory`)
    - Consolidated with most of Phase 3 below: `Calculate`'s body was replaced and the dead conditional chain deleted directly in this step (not deferred), then immediately verified against the unchanged Phase 1 characterization tests as a parity check. One characterization test (`Calculate_NullCategory_FallsBackToFullPrice`) was removed as obsolete, since it pinned the old null-category fallback that Phase 2's `PricingStrategyFactory` step intentionally changed.
- [x] **Phase 3 — Wire together & verify parity**: ~~replace `Calculate`'s body~~; ~~re-run Phase 1 characterization tests unchanged (must pass)~~; ~~delete dead conditional chain~~ (all done in Phase 2's last item); `ShoppingChallenge.cs` split into `CartItem.cs` / `Program.cs` (retains the original top-of-file problem-statement comment) / `GroceryStoreCheckoutCalculator.cs`; 43/43 tests still pass; manual `dotnet run` output confirmed unchanged: `348.90/34.8900/74.5483/67.09347`.
- [x] **Ad hoc — Reorganize into `PricingStrategies/` folders**: all strategy/factory/interface files (main project) and their test files (test project) moved into a `PricingStrategies/` subfolder in each project; namespaces updated to `CodingChallenge.Shopping.PricingStrategies` and `CodingChallenge.Shopping.Tests.PricingStrategies` respectively. `ShoppingChallenge.cs` and `GroceryStoreCheckoutCalculatorDelegationTests.cs` stay at project root (not strategy code) with a `using` added for the new namespace.

- [ ] **Phase 4 — Handle missing-category exception in `Calculate` (queued, planned not yet implemented)**: `PricingStrategyFactory.GetStrategy` keeps throwing `ArgumentException` for both `null` and `""` category unchanged (no factory/strategy changes, `PricingStrategyFactoryTests` stays as-is). `GroceryStoreCheckoutCalculator.Calculate` gains a `try`/`catch (ArgumentException)` around the per-item `_strategyFactory.GetStrategy(item.Category).CalculatePrice(...)` call inside the `foreach` loop, so one bad item no longer aborts pricing for the rest of the cart. On catch, the fallback is decided by inspecting `item.Category`, restoring the *original* pre-refactor per-category semantics that Phase 2's blanket "treat null and empty as equally invalid" decision (see the "Behavior change (intentional)" bullet above) had intentionally dropped:
  - `item.Category == ""` → no-op, contributes nothing to `itemTotal` (matches the original's silent no-op, flagged by its own "oh no! this should not happen!" comment).
  - `item.Category == null` → contributes full price via `new DefaultPricingStrategy().CalculatePrice(item, checkOutDate)` (i.e. `Price * Quantity`), matching the original's catch-all-`else` fallback. Reuses `DefaultPricingStrategy` rather than duplicating its math since that strategy has no category dependency.
  - TDD: add `Calculate_NullCategoryItem_FallsBackToFullPrice`, `Calculate_EmptyCategoryItem_ContributesNothing`, and `Calculate_MixedCart_MissingCategoryItemsDontAbortOtherItems` to `GroceryStoreCheckoutCalculatorCharacterizationTests.cs`, replacing the existing comments there that explain why null/empty are *not* characterized (that reasoning no longer holds once `Calculate` has defined behavior for both again).
  - No logging — no logging infra exists in this console app and none is being introduced for this.
  - Once implemented, revisit and rewrite the "Behavior change (intentional)" bullet above — the factory-level throw is unchanged, but it's no longer the last word on missing-category behavior since `Calculate` now recovers from it per-item.
  - Full plan on disk: `/home/ray/.claude/plans/i-would-like-to-nested-acorn.md`.

### Session breaks

Phases 0–3 complete (43/43 tests passing, `dotnet run` output unchanged from the pre-refactor baseline). Phase 4 above is planned but **not yet implemented** — resume from the plan file to build it test-first.

## Verification commands

- `dotnet test` — run the xUnit suite
- `dotnet build` — confirm the whole solution still builds
- `dotnet run --project CodingChallenge.Shopping` — manually compare console output to pre-refactor run

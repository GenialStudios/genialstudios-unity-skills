---
name: testing-standards
description: Standards for writing deterministic Unity Edit Mode and Play Mode tests using NUnit and Unity Test Runner: AAA pattern, Assert.That constraint model, Awaitable async tests, clean SetUp/TearDown lifecycle, and test .asmdef isolation. Make sure to use this skill whenever creating, updating, or reviewing unit or integration tests in Unity.
---

# Unity Testing Standards

Guidelines for writing maintainable, isolated, and deterministic Edit Mode and Play Mode tests in Unity.

## References

Read these reference implementations as needed:
- [references/edit-mode-tests.cs](references/edit-mode-tests.cs) — Fast, pure C# Edit Mode unit tests using the AAA pattern and NUnit `Assert.That` constraints
- [references/play-mode-tests.cs](references/play-mode-tests.cs) — Play Mode integration tests with `[SetUp]`, `[TearDown]`, and asynchronous `Awaitable` execution

---

## 1. General Testing Rules

1. **AAA Pattern**: Structure every test clearly into **Arrange**, **Act**, and **Assert** phases.
2. **Constraint Model**: Always use `Assert.That(actual, Is.EqualTo(expected))` instead of legacy `Assert.AreEqual` calls.
3. **Assembly Isolation**: Place all tests inside a `Tests/` directory governed by a dedicated test `.asmdef` referencing `UnityEngine.TestRunner` and the target Runtime assembly.
4. **Test Independence**: Tests must never depend on shared static state or execution order.
5. **Explicit Typing**: Apply the project's explicit typing standard (`no var`) inside all test classes.

---

## 2. Edit Mode Testing

Use Edit Mode tests to verify pure C# domain logic that does not require the Unity frame loop.

1. **Fast Domain Verification**: Target pure C# classes, math calculations, data parsers, and state machines.
2. **No Scene Instantiation**: Do not call `Object.Instantiate` or advance engine frames in Edit Mode tests.
3. **Method Naming**: Name test methods using `UnitOfWork_Scenario_ExpectedResult`.

**→ Code: `references/edit-mode-tests.cs`**

---

## 3. Play Mode Testing

Use Play Mode tests to verify `GameObject` lifecycle callbacks, physics interactions, and multi-frame behaviors.

1. **Fresh Environment Setup**: Create clean test objects inside `[SetUp]`.
2. **Mandatory Teardown**: Destroy all created `GameObject` instances inside `[TearDown]` so objects never leak into subsequent tests.

**→ Code: `references/play-mode-tests.cs`**

---

## 4. Asynchronous Testing with `Awaitable`

Validate asynchronous gameplay operations using Unity 6 `Awaitable`.

1. **Async Test Signature**: Prefer `[Test] public async Awaitable` when awaiting `Awaitable` methods or frame steps (`await Awaitable.NextFrameAsync()`).
2. **No Gameplay Coroutines**: Only use `[UnityTest]` returning `IEnumerator` when required by legacy test runner APIs; never introduce Coroutines into production classes under test.

**→ Code: `references/play-mode-tests.cs`**

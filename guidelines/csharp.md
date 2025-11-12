# C# Coding Guidelines

This document provides a summary of best practices and coding standards for C# development, based on the information from `/dennisdoomen/csharpguidelines`.

## General Principles

- Write comments and documentation in US English.
- Document all `public`, `protected`, and `internal` types and members.
- Write XML documentation with other developers in mind.
- Avoid inline comments; only use them to explain complex algorithms or decisions.
- Don't comment out code.

## Naming Conventions

- Avoid short names or names that can be mistaken for other names.
- Name members, parameters, and variables according to their meaning and not their type.
- Name types using nouns, noun phrases, or adjective phrases.
- Name generic type parameters with descriptive names.
- Don't repeat the name of a class or enumeration in its members.
- Properly name properties (e.g., use affirmative phrases for booleans like `CanSeek`).
- Name methods and local functions using verbs or verb-object pairs.
- Postfix asynchronous methods with `Async` or `TaskAsync`.
- Don't prefix fields.
- Don't use abbreviations, with exceptions for well-known acronyms like `Id` and `UI`.

## Class and Member Design

- A class or interface should have a single purpose.
- An interface should be small and focused.
- Use an interface to decouple classes from each other.
- Make all members `private` and types `internal sealed` by default.
- A property, method, or local function should do only one thing.
- Don't expose stateful objects through static members.
- Return an `IEnumerable<T>` or `ICollection<T>` instead of a concrete collection class.
- Properties, arguments, and return values representing strings, collections, or tasks should never be `null`.
- Define parameters as specific as possible.
- Allow properties to be set in any order.
- Don't use mutually exclusive properties.
- It should be possible to treat a derived object as if it were a base class object (Liskov Substitution Principle).
- Don't refer to derived classes from the base class.
- Avoid bidirectional dependencies.
- Classes should have state and behavior and protect the consistency of their internal state.

## Method and Parameter Design

- Don't declare signatures with more than 3 parameters.
- Don't use `ref` or `out` parameters (except for the `TryParse` pattern).
- Avoid signatures that take a `bool` flag.
- Call the more overloaded method from other overloads.
- Only use optional parameters to replace overloads.
- Do not use optional parameters in interface methods or their concrete implementations.
- Avoid using named arguments, except for clarifying boolean parameters in external methods.

## Code Maintainability

- Methods should not exceed 7 statements.
- Avoid conditions with double negatives.
- Don't use "magic" numbers.
- Only use `var` when the type is very obvious.
- Declare and initialize variables as late as possible.
- Assign each variable in a separate statement.
- Favor object and collection initializers over separate statements.
- Don't make explicit comparisons to `true` or `false`.
- Don't change a loop variable inside a `for` loop.
- Avoid nested loops.
- Always add a block after the keywords `if`, `else`, `do`, `while`, `for`, `foreach`, and `case`.
- Always add a `default` block after the last `case` in a `switch` statement.
- Finish every `if-else-if` statement with an `else` clause.
- Be reluctant with multiple `return` statements.

## Asynchronous Programming

- Favor `async`/`await` over `Task` continuations.
- Properly handle exceptions in asynchronous code.
- Understand the use of `Task` and `Task<T>`.
- Avoid deadlocks.

## Exception Handling

- Throw exceptions rather than returning some kind of status value.
- Provide a rich and meaningful exception message text.
- Don't swallow errors by catching generic `Exception`. Catch specific exceptions instead.

## Language and Framework Usage

- Use C# type aliases instead of the types from the `System` namespace (e.g., `int` instead of `System.Int32`).
- Prefer language syntax over explicit calls to underlying implementations (e.g., `int?` instead of `Nullable<int>`).
- Build with the highest warning level.
- Use lambda expressions instead of anonymous methods.
- Only use the `dynamic` keyword when talking to a dynamic object.
- Prefer `is` patterns over `as` operations.
- Evaluate the result of a LINQ expression before returning it.
- Do not use `this` and `base` prefixes unless it is required.
- Use a common layout (indentation, spacing, line length).

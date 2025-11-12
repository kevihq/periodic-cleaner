# .NET Guidelines

This document provides a summary of best practices and guidelines for .NET development, based on information from the official Microsoft documentation.

## General Principles

- **Use the .NET Generic Host**: For applications that require dependency injection, logging, and configuration, use the .NET Generic Host (`Microsoft.Extensions.Hosting`). It provides a robust foundation for modern .NET applications.
- **Resource Management**: Use the `using` statement or `using` declaration for objects that implement `IDisposable` to ensure proper resource cleanup.

## Coding Style and Conventions

- **Static Members**: Access static members using the class name (e.g., `ClassName.StaticMember`), not through a derived class name or an instance.
- **Naming Conventions**:
  - Name methods using verbs or verb phrases to indicate actions (e.g., `CompareTo`, `Split`).
  - Follow standard .NET naming conventions for types, members, and parameters.

## Asynchronous Programming

- **`HttpClient`**: Use a single, shared `HttpClient` instance per application lifecycle to avoid socket exhaustion. Configure its `BaseAddress` for convenience.
- **`Task.WhenAll`**: Use `Task.WhenAll` to await multiple asynchronous operations concurrently, improving performance for I/O-bound tasks.

## Dependency Injection

- **`Microsoft.Extensions.DependencyInjection`**: Use this library for implementing dependency injection. It helps manage object lifecycles and decouple components.
- **`IHttpClientFactory`**: Use `IHttpClientFactory` to manage `HttpClient` instances in applications that use dependency injection.

## Configuration

- **`Microsoft.Extensions.Configuration`**: Use this library to manage application settings. It supports various configuration sources like JSON files, environment variables, and command-line arguments.

## Logging

- **`Microsoft.Extensions.Logging`**: Use this library for logging. It provides a flexible and extensible logging API with support for various logging providers (e.g., Console, Debug, third-party providers).

## Events

- **Event Publishing**: Conform to .NET guidelines when publishing events. Use `EventHandler` or the generic `EventHandler<T>` and protect event invocations with a null check.

## C# Language Features

- **Ranges and Indices**: Use the `..` operator to create `System.Range` objects for slicing collections and strings. This provides a concise and readable syntax.
- **Default Interface Methods**: Use default interface methods to add new members to interfaces without breaking existing implementations.
- **Collection Expressions (C# 12)**: Use the new collection expression syntax for creating arrays, lists, and other collections, including the spread element (`..`) to combine collections.

## Performance

- **Readonly Structs**: Use the `readonly` modifier on structs to make them immutable, which can improve performance and prevent unintended modifications.
- **CommunityToolkit.HighPerformance**: For performance-critical scenarios, consider using this toolkit which provides helpers for working with buffers, memory, and other low-level constructs.

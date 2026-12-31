# Lab 16 — Dependency Injection (DI) Design Pattern (C#)

C# console application demonstrating **Dependency Injection** from the SMT course.

A class receives the objects (dependencies) it needs from outside instead of creating them itself — here `MessageService` does **not** create `EmailSender` or `SmsSender`; it receives an `IMessageSender` through its constructor.

## Video lecture

- Lab 16: https://www.youtube.com/watch?v=n3q3R2mmQU0

## Project structure

```
Lab16/
├── Lab16.slnx
├── Lab16.csproj
├── IMessageSender.cs   # Interface (the dependency)
├── EmailSender.cs      # Implementation 1
├── SmsSender.cs        # Implementation 2
├── MessageService.cs   # Receives the dependency via constructor
├── Program.cs          # Client — injects the dependency
├── README.md
└── .gitignore
```

## How to run

```bash
dotnet run
```

Or open `Lab16.slnx` in **Visual Studio Community** and press **F5**.

## Expected output

```
Email: Welcome to DI Pattern!
```

To switch from Email to SMS, simply change one line in `Program.cs`:

```csharp
IMessageSender sender = new SmsSender();
```

**No changes are required in the `MessageService` class!**

## Types of Dependency Injection

| Type | Description |
|------|-------------|
| **Constructor Injection** (recommended) | Dependency provided through constructor |
| Property Injection | Dependency provided through a property |
| Method Injection | Dependency provided through a method parameter |

## Key points

- **Loose coupling**: classes are independent of specific implementations.
- **Testability**: easy to replace dependencies with mock objects.
- **Best use cases**: ASP.NET Core services, repository pattern, unit testing, switching implementations (Email/SMS/WhatsApp).
- **Real-world**: ASP.NET Core has a built-in DI container (`builder.Services.AddScoped<IProductRepository, ProductRepository>()`).

> **Exam/interview reminder:** Dependency Injection is a technique for implementing **Inversion of Control (IoC)**, where dependencies are supplied to a class from outside rather than created inside it.
>
> **Key concept:** Program to an interface, not an implementation.

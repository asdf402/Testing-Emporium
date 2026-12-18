# Aurora's Emporium

A C# inventory management project designed to practice automated testing with xUnit, focusing on unit tests, functional tests, and business logic validation.

## Project Objective

The goal is to derive test cases from a given set of requirements and verify the expected behavior of an inventory management library.

- Fork the repository.
- Create a new .NET class library and unit test (NUnit, xUnit, MSTest) project
- Stub out the implementation to make the test compile.
  - You MAY implement the class library.
- Implement the test cases.

The original assignment focuses on implementing tests. The application logic is only partially implemented, with some methods provided as stubs.

For the detailed specification and business rules, see [REQUIREMENTS.md](REQUIREMENTS.md).

## Testing

The test project is divided into two categories:

- `ItemTests`: Unit tests for individual item classes, including their properties and input validation.
- `FunctionalTests`: Tests for inventory operations and interactions between items, including stock management, sorting, pricing-related behavior, and quality updates.

The test suite includes valid and invalid inputs, boundary cases, and expected exceptions.

## Technologies

- C# / .NET 8
- xUnit
- Coverlet

## Running the Tests

From the repository root:

```bash
dotnet test Emporium.sln
```

**Note:** Only methods marked with a test attribute are discovered by xUnit. Some test methods and application features are still incomplete.

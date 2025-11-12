# MSTest Best Practices

This document provides a summary of best practices and guidelines for using the MSTest framework for unit testing in .NET applications, based on information from the official Microsoft documentation.

## Getting Started

- **Installation**: Add the `MSTest.TestFramework` and `MSTest.TestAdapter` NuGet packages to your test project.
  ```xml
  <ItemGroup>
    <PackageReference Include="MSTest.TestAdapter" Version="3.3.1" />
    <PackageReference Include="MSTest.TestFramework" Version="3.3.1" />
  </ItemGroup>
  ```
- **Basic Test Structure**:
  ```csharp
  using Microsoft.VisualStudio.TestTools.UnitTesting;

  [TestClass]
  public class MyTests
  {
      [TestMethod]
      public void MyTestMethod()
      {
          // Arrange
          // Act
          // Assert
      }
  }
  ```

## Writing Tests

- **Attributes**:
  - `[TestClass]`: Marks a class as a container for tests.
  - `[TestMethod]`: Marks a method as a test.
  - `[DataTestMethod]`: Marks a method as a data-driven test.
  - `[DataRow(...)]`: Provides inline data for a data-driven test.
  - `[DynamicData(...)]`: Provides data from a method or property for a data-driven test.
- **Assertions**: Use the `Assert` class to verify the outcome of your tests.
  - `Assert.AreEqual(expected, actual)`
  - `Assert.IsTrue(condition)`
  - `Assert.IsFalse(condition)`
  - `Assert.IsNotNull(object)`
  - `Assert.ThrowsException<T>(action)`
- **Initialization and Cleanup**:
  - `[TestInitialize]`: Runs before each test method in a class.
  - `[TestCleanup]`: Runs after each test method in a class.
  - `[ClassInitialize]`: Runs once before any tests in a class are run. Must be `static` and take a `TestContext` parameter.
  - `[ClassCleanup]`: Runs once after all tests in a class have run. Must be `static`.
  - `[AssemblyInitialize]`: Runs once before any tests in the assembly are run.
  - `[AssemblyCleanup]`: Runs once after all tests in the assembly have run.

## Data-Driven Testing

- Use `[DataTestMethod]` with `[DataRow]` for simple, inline data.
  ```csharp
  [DataTestMethod]
  [DataRow(1, 2, 3)]
  [DataRow(4, 5, 9)]
  public void Add_SimpleValues_ReturnsSum(int a, int b, int expected)
  {
      var result = a + b;
      Assert.AreEqual(expected, result);
  }
  ```
- Use `[DynamicData]` for more complex or dynamically generated data.
  ```csharp
  [DataTestMethod]
  [DynamicData(nameof(GetTestData), DynamicDataSourceType.Method)]
  public void MyDynamicDataTest(int value)
  {
      Assert.IsTrue(value > 0);
  }

  public static IEnumerable<object[]> GetTestData()
  {
      yield return new object[] { 1 };
      yield return new object[] { 2 };
  }
  ```

## Running Tests

- **Visual Studio**: Use the Test Explorer window to run and debug tests.
- **.NET CLI**: Use the `dotnet test` command to run tests from the command line.
- **Filtering Tests**: Use `[TestCategory("CategoryName")]` to group tests and run specific categories.
  ```bash
  dotnet test --filter "TestCategory=Fast"
  ```

## Configuration

- **`.runsettings` file**: Customize test execution behavior using a `.runsettings` file. This can be used to configure things like parallel execution, test timeouts, and data collectors.
  ```xml
  <RunSettings>
    <MSTest>
      <Parallelize>
        <Workers>4</Workers>
        <Scope>MethodLevel</Scope>
      </Parallelize>
    </MSTest>
  </RunSettings>
  ```

## Advanced Topics

- **Custom Assertions**: Create custom assertion methods to encapsulate complex validation logic and improve the readability of your tests.
- **Extensibility**: MSTest is extensible, allowing you to create custom attributes and test data sources.

using NetArchTest.Rules;
using Shouldly;

namespace ArchitectureTests.Layers;

/// <summary>
/// Contains tests to verify the architectural integrity of the application layers, ensuring that dependencies between
/// </summary>
public class LayerTests : BaseTest
{
    /// <summary>
    /// Verifies that the domain assembly does not have a dependency on the application assembly.
    /// </summary>
    /// <remarks>This test ensures that the domain layer remains independent from the application layer,
    /// promoting a clean architecture and separation of concerns.</remarks>
    [Fact]
    public void Domain_Should_NotHaveDependencyOnApplication()
    {
        TestResult result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOn("Application")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that the domain layer does not have a dependency on the infrastructure layer, ensuring proper
    /// separation of concerns.
    /// </summary>
    /// <remarks>This test checks the architectural integrity of the application by confirming that the domain
    /// layer remains independent from the infrastructure layer, which is crucial for maintaining a clean
    /// architecture.</remarks>
    [Fact]
    public void DomainLayer_ShouldNotHaveDependencyOn_InfrastructureLayer()
    {
        TestResult result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOn(InfrastructureAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that the domain layer does not have a dependency on the presentation layer, ensuring a clean separation
    /// of concerns.
    /// </summary>
    /// <remarks>This test checks the architecture of the application to confirm that the domain layer remains
    /// independent from the presentation layer, which is crucial for maintaining a modular and testable
    /// codebase.</remarks>
    [Fact]
    public void DomainLayer_ShouldNotHaveDependencyOn_PresentationLayer()
    {
        TestResult result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that the application layer does not have a direct dependency on the infrastructure layer, ensuring
    /// proper separation of concerns.
    /// </summary>
    /// <remarks>This test checks the architectural integrity of the application by confirming that the
    /// application layer remains independent of the infrastructure layer, which is crucial for maintainability and
    /// scalability.</remarks>
    [Fact]
    public void ApplicationLayer_ShouldNotHaveDependencyOn_InfrastructureLayer()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly)
            .Should()
            .NotHaveDependencyOn(InfrastructureAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that the application layer does not have a dependency on the presentation layer, ensuring a clean
    /// separation of concerns.
    /// </summary>
    /// <remarks>This test checks the architecture of the application to confirm that the application layer
    /// remains independent from the presentation layer, which is crucial for maintainability and scalability.</remarks>
    [Fact]
    public void ApplicationLayer_ShouldNotHaveDependencyOn_PresentationLayer()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly)
            .Should()
            .NotHaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that the infrastructure layer does not have a dependency on the presentation layer, ensuring a clean
    /// </summary>
    [Fact]
    public void InfrastructureLayer_ShouldNotHaveDependencyOn_PresentationLayer()
    {
        TestResult result = Types.InAssembly(InfrastructureAssembly)
            .Should()
            .NotHaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }
}

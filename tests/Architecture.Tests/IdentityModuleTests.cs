using System.Reflection;

using NetArchTest.Rules;

using Xunit;

namespace Basira.Architecture.Tests;

public class IdentityModuleTests
{
    private const string Prefix = "Basira.Modules.Identity";

    private static readonly Assembly DomainAssembly =
        typeof(Modules.Identity.Domain.AssemblyReference).Assembly;
    private static readonly Assembly ApplicationAssembly =
        typeof(Modules.Identity.Application.AssemblyReference).Assembly;
    private static readonly Assembly InfrastructureAssembly =
        typeof(Modules.Identity.Infrastructure.AssemblyReference).Assembly;
    private static readonly Assembly ContractsAssembly =
        typeof(Modules.Identity.Contracts.AssemblyReference).Assembly;

    [Fact]
    public void Domain_should_not_depend_on_outer_layers_or_frameworks()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                $"{Prefix}.Application",
                $"{Prefix}.Infrastructure",
                $"{Prefix}.Api",
                "Microsoft.EntityFrameworkCore",
                "Npgsql")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Application_should_not_depend_on_infrastructure_or_api()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny($"{Prefix}.Infrastructure", $"{Prefix}.Api")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Infrastructure_should_not_depend_on_api()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn($"{Prefix}.Api")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Contracts_should_not_depend_on_other_layers()
    {
        var result = Types.InAssembly(ContractsAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                $"{Prefix}.Domain",
                $"{Prefix}.Application",
                $"{Prefix}.Infrastructure",
                $"{Prefix}.Api")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    private static string Describe(TestResult result) =>
        result.IsSuccessful
            ? string.Empty
            : "Violating types: " + string.Join(", ", result.FailingTypeNames ?? []);
}
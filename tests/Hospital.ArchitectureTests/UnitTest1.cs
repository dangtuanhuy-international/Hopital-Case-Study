using FluentAssertions;
using Hospital.Application;
using Hospital.Domain;
using NetArchTest.Rules;
namespace Hospital.ArchitectureTests;

public sealed class DependencyTests
{
    [Fact] public void Domain_does_not_depend_on_outer_layers() => Types.InAssembly(typeof(Entity).Assembly).ShouldNot().HaveDependencyOnAny("Hospital.Application", "Hospital.Infrastructure", "Hospital.Api").GetResult().IsSuccessful.Should().BeTrue();
    [Fact] public void Application_does_not_depend_on_web_or_infrastructure() => Types.InAssembly(typeof(CreatePatientCommand).Assembly).ShouldNot().HaveDependencyOnAny("Hospital.Infrastructure", "Hospital.Api", "Hospital.Bff", "Hospital.Identity").GetResult().IsSuccessful.Should().BeTrue();
    [Fact] public void Commands_are_immutable_records() => typeof(CreatePatientCommand).GetMethod("<Clone>$").Should().NotBeNull();
}

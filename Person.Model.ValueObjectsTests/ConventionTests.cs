using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace Person.Model.ValueObjects.Tests;

public class ConventionTests
{
    private static readonly Assembly TestAssembly = typeof(ConventionTests).Assembly;

    [Test]
    public void Assembly_UsesInstancePerTestCase()
    {
        var attribute = TestAssembly.GetCustomAttribute<FixtureLifeCycleAttribute>();

        Assert.That(attribute, Is.Not.Null, "AssemblyConfig.cs must set FixtureLifeCycle.");
        Assert.That(attribute!.LifeCycle, Is.EqualTo(LifeCycle.InstancePerTestCase));
    }

    [Test]
    public void Assembly_RunsTestsInParallel()
    {
        var attribute = TestAssembly.GetCustomAttribute<ParallelizableAttribute>();

        Assert.That(attribute, Is.Not.Null, "AssemblyConfig.cs must set Parallelizable.");
        Assert.That(attribute!.Scope, Is.EqualTo(ParallelScope.All));
    }

    [Test]
    public void NoType_UsesSingleInstanceLifeCycle()
    {
        var offenders = TestAssembly.GetTypes()
            .Where(type => type.GetCustomAttributes<FixtureLifeCycleAttribute>(inherit: false)
                .Any(attribute => attribute.LifeCycle == LifeCycle.SingleInstance))
            .Select(type => type.FullName)
            .ToList();

        Assert.That(offenders, Is.Empty);
    }
}

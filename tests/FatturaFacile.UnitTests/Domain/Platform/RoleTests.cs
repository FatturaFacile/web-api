// <copyright file="RoleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class RoleTests
{
    [Fact]
    public void Constructor_NormalizesKeyAndName()
    {
        var role = new Role(" Sales_Manager ", "  Sales manager ", isSystem: true);

        Assert.Equal("sales_manager", role.Key);
        Assert.Equal("Sales manager", role.Name);
        Assert.True(role.IsSystem);
        Assert.Null(role.Description);
        Assert.Null(role.TenantId);
    }

    [Fact]
    public void Constructor_DefaultsToNonSystem() => Assert.False(new Role("k", "n").IsSystem);

    [Theory]
    [InlineData(" ", "Name")]
    [InlineData("key", "")]
    public void Constructor_BlankArguments_Throw(string key, string name) =>
        Assert.Throws<ArgumentException>(() => new Role(key, name));

    [Fact]
    public void Describe_SetsNameAndDescription()
    {
        var role = new Role("k", "n");

        role.Describe(" New ", " Some text ");

        Assert.Equal("New", role.Name);
        Assert.Equal("Some text", role.Description);

        role.Describe("New", "  ");

        Assert.Null(role.Description);
        Assert.Throws<ArgumentException>(() => role.Describe(" ", null));
    }

    [Fact]
    public void AssignTenant_SetsTenant()
    {
        var role = new Role("k", "n");
        var tenant = Guid.NewGuid();

        role.AssignTenant(tenant);

        Assert.Equal(tenant, role.TenantId);
    }
}

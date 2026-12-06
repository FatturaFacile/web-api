// <copyright file="ModulePermissionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class ModulePermissionTests
{
    [Fact]
    public void Constructor_NormalizesModuleAndCleansLists()
    {
        var permission = new ModulePermission(
            "  Sales ",
            ModuleAccessLevel.Write,
            [" admin ", "admin", " ", "owner"],
            ["sales.extra", " sales.extra ", string.Empty]);

        Assert.Equal("sales", permission.Module);
        Assert.Equal(ModuleAccessLevel.Write, permission.Access);
        Assert.Equal(["admin", "owner"], permission.AllowedRoles);
        Assert.Equal(["sales.extra"], permission.Grants);
    }

    [Fact]
    public void Constructor_WithoutGrants_HasEmptyGrants() =>
        Assert.Empty(new ModulePermission("sales", ModuleAccessLevel.Read, ["admin"]).Grants);

    [Fact]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentException>(() => new ModulePermission(" ", ModuleAccessLevel.Read, []));
        Assert.Throws<ArgumentNullException>(() => new ModulePermission("sales", ModuleAccessLevel.Read, null!));
    }

    [Fact]
    public void Replace_SwapsBothLists()
    {
        var permission = new ModulePermission("sales", ModuleAccessLevel.Read, ["admin"], ["g1"]);

        permission.Replace(["member"], ["g2", "g3"]);

        Assert.Equal(["member"], permission.AllowedRoles);
        Assert.Equal(["g2", "g3"], permission.Grants);
    }

    [Fact]
    public void Replace_NullArguments_Throw()
    {
        var permission = new ModulePermission("sales", ModuleAccessLevel.Read, ["admin"]);

        Assert.Throws<ArgumentNullException>(() => permission.Replace(null!, []));
        Assert.Throws<ArgumentNullException>(() => permission.Replace([], null!));
    }

    [Fact]
    public void MaterializationConstructor_HasEmptyModule()
    {
        var permission = (ModulePermission)Activator.CreateInstance(typeof(ModulePermission), nonPublic: true)!;

        Assert.Equal(string.Empty, permission.Module);
        Assert.Empty(permission.AllowedRoles);
        Assert.Empty(permission.Grants);
    }
}

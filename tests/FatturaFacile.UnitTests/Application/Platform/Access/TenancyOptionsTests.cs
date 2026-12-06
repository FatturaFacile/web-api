// <copyright file="TenancyOptionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class TenancyOptionsTests
{
    [Fact]
    public void Defaults_RequireContextAndTreatReadonlyAccountantAsReadOnly()
    {
        var options = new TenancyOptions();

        Assert.Equal("Tenancy", TenancyOptions.SectionName);
        Assert.True(options.RequireRequestContext);
        Assert.Equal(["accountant_readonly"], options.ReadOnlyRoles);
        Assert.Empty(options.ReadOnlySafeRoutes);
        Assert.Equal(60, options.MaintenanceRetryAfterSeconds);
    }
}

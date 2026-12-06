// <copyright file="PaymentImportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class PaymentImportTests
{
    [Fact]
    public void New_StartsEmpty()
    {
        var user = Guid.NewGuid();

        var import = new PaymentImport(" statement.xml ", user);

        Assert.Equal(("statement.xml", PaymentImport.CamtFormat, user), (import.FileName, import.Format, import.UserId));
        Assert.Equal((0, 0, 0, 0m), (import.TotalEntries, import.MatchedEntries, import.DuplicateEntries, import.TotalFees));
        Assert.Null(import.TenantId);
    }

    [Fact]
    public void New_RequiresAFileName() =>
        Assert.Throws<ArgumentException>(() => new PaymentImport(" ", userId: null));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var import = new PaymentImport("a.xml", userId: null);

        import.AssignTenant(tenant);

        Assert.Equal(tenant, import.TenantId);
    }

    [Fact]
    public void SetTotalEntries_StoresTheCount()
    {
        var import = new PaymentImport("a.xml", userId: null);

        import.SetTotalEntries(4);

        Assert.Equal(4, import.TotalEntries);
    }

    [Fact]
    public void SetTotalEntries_RejectsANegativeCount() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaymentImport("a.xml", userId: null).SetTotalEntries(-1));

    [Fact]
    public void SetOutcome_StoresTheCountersAndCountMatchAddsOne()
    {
        var import = new PaymentImport("a.xml", userId: null);

        import.SetOutcome(2, 1, 3.5m);
        import.CountMatch();

        Assert.Equal((3, 1, 3.5m), (import.MatchedEntries, import.DuplicateEntries, import.TotalFees));
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(0, 0, -1)]
    public void SetOutcome_RejectsNegativeValues(int matched, int duplicates, int fees) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaymentImport("a.xml", userId: null).SetOutcome(matched, duplicates, fees));
}

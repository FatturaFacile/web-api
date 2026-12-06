// <copyright file="PassiveInvoiceLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PassiveInvoiceLineTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public void New_StoresTheMandatoryFields()
    {
        var invoice = Guid.NewGuid();

        var line = new PassiveInvoiceLine(invoice, 2, "Service", 10m, 20m, 22m);

        Assert.Equal((invoice, 2, "Service", 10m, 20m, 22m), (line.PassiveInvoiceId, line.LineNumber, line.Description, line.UnitPrice, line.LineTotal, line.TaxRate));
        Assert.Null(line.Quantity);
        Assert.False(line.IsCapitalAsset);
        Assert.Null(line.CostAccountId);
        Assert.Null(line.TenantId);
    }

    [Fact]
    public void New_AcceptsANullDescriptionAsEmpty() =>
        Assert.Equal(string.Empty, new PassiveInvoiceLine(Guid.NewGuid(), 1, null!, 0m, 0m, 0m).Description);

    [Fact]
    public void SetDetails_TrimsTheFields()
    {
        var line = NewLine();

        line.SetDetails(3m, " pcs ", " N6.1 ");

        Assert.Equal((3m, "pcs", "N6.1"), (line.Quantity, line.UnitOfMeasure, line.VatNature));
        line.SetDetails(null, " ", null);
        Assert.Null(line.UnitOfMeasure);
        Assert.Null(line.VatNature);
    }

    [Fact]
    public void SetCostAccountAndTenant_StoreTheValues()
    {
        var line = NewLine();
        var account = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        line.SetCostAccount(account, "rule");
        line.AssignTenant(tenant);

        Assert.Equal((account, "rule", tenant), (line.CostAccountId, line.CostAccountSource, line.TenantId));
        Assert.Throws<ArgumentException>(() => line.SetCostAccount(account, string.Empty));
    }

    [Fact]
    public void SetCompetence_StoresAValidPeriodAndClearsIt()
    {
        var line = NewLine();

        line.SetCompetence(Day, Day.AddDays(30));
        Assert.Equal((Day, Day.AddDays(30)), (line.CompetenceStartDate, line.CompetenceEndDate));

        line.SetCompetence(Day, Day);
        Assert.Equal(Day, line.CompetenceEndDate);

        line.SetCompetence(null, null);
        Assert.Null(line.CompetenceStartDate);
        Assert.Null(line.CompetenceEndDate);
    }

    [Fact]
    public void SetCompetence_RejectsHalfAPeriodAndAnEndBeforeTheStart()
    {
        var line = NewLine();

        Assert.Throws<ArgumentException>(() => line.SetCompetence(Day, null));
        Assert.Throws<ArgumentException>(() => line.SetCompetence(null, Day));
        Assert.Throws<ArgumentException>(() => line.SetCompetence(Day, Day.AddDays(-1)));
    }

    private static PassiveInvoiceLine NewLine() => new(Guid.NewGuid(), 1, "Service", 1m, 1m, 0m);
}

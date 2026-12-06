// <copyright file="InvoiceCreditApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class InvoiceCreditApplicationTests
{
    [Fact]
    public void New_CopiesTheLinksTheAmountAndTheDate()
    {
        var note = Guid.NewGuid();
        var target = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();

        var application = new InvoiceCreditApplication(note, target, 12.5m, new DateOnly(2026, 3, 1));
        application.AssignTenant(tenant);
        application.Record(user, "settled");

        Assert.Equal((note, target, 12.5m, new DateOnly(2026, 3, 1)), (application.CreditNoteId, application.TargetInvoiceId, application.AppliedAmount, application.ApplicationDate));
        Assert.Equal((tenant, user, "settled"), (application.TenantId, application.AppliedBy, application.Notes));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void New_RefusesAnAmountThatIsNotPositive(int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new InvoiceCreditApplication(Guid.NewGuid(), Guid.NewGuid(), amount, new DateOnly(2026, 3, 1)));
}

// <copyright file="InvoiceLifecycleRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceLifecycleRulesTests
{
    [Fact]
    public void AssertUpdatable_ForbidsAPaidInvoiceOnly()
    {
        var invoice = Create();
        InvoiceLifecycleRules.AssertUpdatable(invoice);

        invoice.ApplyCollected(122m);

        Assert.Throws<ForbiddenAccessException>(() => InvoiceLifecycleRules.AssertUpdatable(invoice));
        Assert.Throws<ArgumentNullException>(() => InvoiceLifecycleRules.AssertUpdatable(null!));
    }

    [Fact]
    public void AssertDeletable_AllowsAnUnpaidDraft()
    {
        InvoiceLifecycleRules.AssertDeletable(Create(InvoiceTypes.Proforma));

        Assert.Throws<ArgumentNullException>(() => InvoiceLifecycleRules.AssertDeletable(null!));
    }

    [Fact]
    public void AssertDeletable_ForbidsPostedAndPaidInvoices()
    {
        var posted = Create();
        posted.Issue(DateTime.UtcNow, by: null);
        var partial = Create(InvoiceTypes.Proforma);
        partial.ApplyCollected(10m);

        Assert.Throws<ForbiddenAccessException>(() => InvoiceLifecycleRules.AssertDeletable(posted));
        Assert.Throws<ForbiddenAccessException>(() => InvoiceLifecycleRules.AssertDeletable(partial));
    }

    [Fact]
    public void AssertDueDateChangeable_RequiresADraftAndADateNotBeforeTheDocument()
    {
        var draft = Create(InvoiceTypes.Proforma);
        var posted = Create();
        posted.Issue(DateTime.UtcNow, by: null);

        InvoiceLifecycleRules.AssertDueDateChangeable(draft, null);
        InvoiceLifecycleRules.AssertDueDateChangeable(draft, new DateOnly(2026, 3, 1));

        Assert.Throws<RequestValidationException>(() => InvoiceLifecycleRules.AssertDueDateChangeable(posted, null));
        Assert.Throws<RequestValidationException>(() => InvoiceLifecycleRules.AssertDueDateChangeable(draft, new DateOnly(2026, 2, 28)));
        Assert.Throws<ArgumentNullException>(() => InvoiceLifecycleRules.AssertDueDateChangeable(null!, null));
    }

    private static Invoice Create(string type = InvoiceTypes.Standard)
    {
        var invoice = new Invoice(Guid.CreateVersion7(), "INV-1", type, new DateOnly(2026, 3, 1), "EUR");
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
        return invoice;
    }
}

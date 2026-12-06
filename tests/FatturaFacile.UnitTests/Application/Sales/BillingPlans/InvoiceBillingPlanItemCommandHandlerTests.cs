// <copyright file="InvoiceBillingPlanItemCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class InvoiceBillingPlanItemCommandHandlerTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.InvoiceHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Command_DefaultsToNoOverrides() =>
        Assert.Same(BillingOverrides.None, new InvoiceBillingPlanItemCommand(Guid.NewGuid(), Guid.NewGuid()).Overrides);

    [Fact]
    public async Task Handle_DelegatesToTheInvoicerWithTheOverrides()
    {
        var order = _harness.AddBillableOrder();
        var (plan, items) = _harness.AddPlan(order, (1000m, 0));
        var command = new InvoiceBillingPlanItemCommand(plan.Id, items[0].Id)
        {
            Overrides = new BillingOverrides { Notes = new Optional<string?>("From the plan") },
        };

        var dto = await _harness.InvoiceHandler().Handle(command, CancellationToken.None);

        Assert.Equal((order.Id, 1000m), (dto.SalesOrderId, dto.TotalNet));
        Assert.Equal("From the plan", Assert.Single(_harness.Invoices.Invoices.Added).Notes);
    }
}

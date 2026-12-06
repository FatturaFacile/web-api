// <copyright file="InvoiceMatchValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchValidatorsTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchValidatorsTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Run_RequiresAnExistingInvoiceAndOrder()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        Assert.Empty(await _harness.ValidateAsync(new RunInvoiceMatchCommand(invoice.Id, order.Id)));
        Assert.Empty(await _harness.ValidateAsync(new RunInvoiceMatchCommand(invoice.Id, null)));
        Assert.Contains("passive_invoice_id", (await _harness.ValidateAsync(new RunInvoiceMatchCommand(null, null))).Keys);
        Assert.Contains("passive_invoice_id", (await _harness.ValidateAsync(new RunInvoiceMatchCommand(Guid.NewGuid(), null))).Keys);
        Assert.Contains("purchase_order_id", (await _harness.ValidateAsync(new RunInvoiceMatchCommand(invoice.Id, Guid.NewGuid()))).Keys);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(1, true)]
    [InlineData(500, true)]
    [InlineData(0, false)]
    [InlineData(501, false)]
    public async Task Batch_TheLimitIsBetween1And500(int? limit, bool valid)
    {
        var errors = await _harness.ValidateAsync(new RunInvoiceMatchBatchCommand(null, limit, null));

        Assert.Equal(valid, errors.Count == 0);
        Assert.Equal(!valid, errors.ContainsKey("limit"));
    }

    [Fact]
    public async Task List_ChecksTheFilters()
    {
        var grid = new FatturaFacile.Application.Grid.GridRequest();

        Assert.Empty(await _harness.ValidateAsync(new ListInvoiceMatchRunsQuery(grid, InvoiceMatchStatuses.Matched, InvoiceMatchTypes.ThreeWay, Guid.NewGuid().ToString(), "abc", "blocked")));
        Assert.Contains("status", (await _harness.ValidateAsync(new ListInvoiceMatchRunsQuery(grid, Status: "bogus"))).Keys);
        Assert.Contains("match_type", (await _harness.ValidateAsync(new ListInvoiceMatchRunsQuery(grid, MatchType: "bogus"))).Keys);
        Assert.Contains("supplier_id", (await _harness.ValidateAsync(new ListInvoiceMatchRunsQuery(grid, SupplierId: "x"))).Keys);
        Assert.Contains("queue", (await _harness.ValidateAsync(new ListInvoiceMatchRunsQuery(grid, Queue: "other"))).Keys);
        Assert.Contains("search", (await _harness.ValidateAsync(new ListInvoiceMatchRunsQuery(grid, Search: new string('a', 101)))).Keys);
    }

    [Fact]
    public async Task Resolutions_NeedTheirReasonsAndLines()
    {
        var id = Guid.NewGuid();
        var line = Guid.NewGuid().ToString();

        Assert.Empty(await _harness.ValidateAsync(new OverrideInvoiceMatchCommand(id, "Approved by the buyer")));
        Assert.Contains("reason", (await _harness.ValidateAsync(new OverrideInvoiceMatchCommand(id, "no"))).Keys);
        Assert.Contains("reason", (await _harness.ValidateAsync(new RematchInvoiceMatchCommand(id, null))).Keys);
        Assert.Contains("reason", (await _harness.ValidateAsync(new RequestInvoiceMatchCreditNoteCommand(id, null, null))).Keys);
        Assert.Contains("expected_credit_amount", (await _harness.ValidateAsync(new RequestInvoiceMatchCreditNoteCommand(id, "Wrong", -1m))).Keys);
        Assert.Empty(await _harness.ValidateAsync(new RequestInvoiceMatchCreditNoteCommand(id, "Wrong", 0m)));
        Assert.Empty(await _harness.ValidateAsync(new ResolveInvoiceMatchPartiallyCommand(id, "Accept", [line])));
        Assert.Contains("line_ids", (await _harness.ValidateAsync(new ResolveInvoiceMatchPartiallyCommand(id, "Accept", null))).Keys);
        Assert.Contains("line_ids", (await _harness.ValidateAsync(new ResolveInvoiceMatchPartiallyCommand(id, "Accept", []))).Keys);
        Assert.Contains("line_ids.0", (await _harness.ValidateAsync(new ResolveInvoiceMatchPartiallyCommand(id, "Accept", ["x"]))).Keys);
        Assert.Contains("line_ids.1", (await _harness.ValidateAsync(new ResolveInvoiceMatchPartiallyCommand(id, "Accept", [line, line]))).Keys);
    }
}

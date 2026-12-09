// <copyright file="InvoiceMatchPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchPresenterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchPresenterTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void MapRun_CopiesTheRunTheInvoiceAndTheDocumentNames()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        var run = _harness.AddMatchRun(invoice, order, InvoiceMatchStatuses.BlockedDiscrepancy, variance: 4m);

        var dto = InvoiceMatchPresenter.MapRun(run, invoice, ("Alpha", "PO-7"), detail: null);

        Assert.Equal((run.Id, invoice.Id, invoice.InvoiceNumber, invoice.Date, invoice.DueDate), (dto.Id, dto.PassiveInvoiceId, dto.InvoiceNumber, dto.InvoiceDate, dto.InvoiceDueDate));
        Assert.Equal((invoice.TotalAmount, "Alpha", "PO-7", InvoiceMatchTypes.ThreeWay), (dto.InvoiceTotalAmount, dto.SupplierName, dto.PoNumber, dto.MatchType));
        Assert.Equal((InvoiceMatchStatuses.BlockedDiscrepancy, true, 4m, true), (dto.Status, dto.IsBlocking, dto.VarianceAmount, dto.IsCurrent));
        Assert.Equal(("[]", "[]"), (dto.Reasons, dto.ToleranceSnapshot));
        Assert.Null(dto.Lines);
        Assert.Null(dto.Resolutions);
    }

    [Fact]
    public void MapRun_WithoutInvoiceNamesOrDetailLeavesThemEmpty()
    {
        var run = new InvoiceMatchingRun(Guid.NewGuid(), InvoiceMatchTypes.TwoWay, InvoiceMatchStatuses.Matched, _harness.Now);

        var dto = InvoiceMatchPresenter.MapRun(run, invoice: null, (null, null), detail: null);

        Assert.Null(dto.InvoiceNumber);
        Assert.Null(dto.InvoiceDate);
        Assert.Null(dto.SupplierName);
        Assert.Null(dto.PoNumber);
        Assert.False(dto.IsBlocking);
    }

    [Fact]
    public void MapRun_CarriesTheDetailWhenGiven()
    {
        var run = new InvoiceMatchingRun(Guid.NewGuid(), InvoiceMatchTypes.TwoWay, InvoiceMatchStatuses.Matched, _harness.Now);
        var line = InvoiceMatchPresenter.MapLine(new InvoiceMatchLine(run.Id, 1, InvoiceMatchLineStatuses.Matched));

        var dto = InvoiceMatchPresenter.MapRun(run, null, (null, null), ([line], []));

        Assert.Equal(line, Assert.Single(dto.Lines!));
        Assert.Empty(dto.Resolutions!);
    }

    [Fact]
    public void MapLine_CopiesTheFigures()
    {
        var line = new InvoiceMatchLine(Guid.NewGuid(), 3, InvoiceMatchLineStatuses.PriceVariance);
        var invoiceLine = Guid.NewGuid();
        var orderLine = Guid.NewGuid();
        var rule = Guid.NewGuid();
        line.Link(invoiceLine, orderLine, "Bolt");
        line.Record(new InvoiceMatchLineFigures(true, 10m, 8m, 1m, 9m, 5m, 6m, 1m, 1m, 20m, 9m, 0.5m, 2m, 40m), rule, "[\"why\"]");

        var dto = InvoiceMatchPresenter.MapLine(line);

        Assert.Equal((3, "Bolt", orderLine, invoiceLine, InvoiceMatchLineStatuses.PriceVariance, true), (dto.LineNumber, dto.Description, dto.PurchaseOrderLineId, dto.PassiveInvoiceLineId, dto.Status, dto.IsBlocking));
        Assert.Equal((10m, 8m, 1m, 9m), (dto.OrderedQuantity, dto.ReceivedQuantity, dto.PreviouslyInvoicedQuantity, dto.InvoicedQuantity));
        Assert.Equal((5m, 6m, 1m, 1m, 20m, 9m), (dto.OrderedUnitPrice, dto.InvoicedUnitPrice, dto.QuantityVariance, dto.PriceVariance, dto.PriceVariancePercent, dto.AmountVariance));
        Assert.Equal((0.5m, 2m, 40m, (Guid?)rule, "[\"why\"]"), (dto.AllowedQuantityVariance, dto.AllowedAmountVariance, dto.GrIrAmount, dto.ToleranceRuleId, dto.Reasons));
    }

    [Fact]
    public void MapLine_AMissingReasonListIsAnEmptyArray()
    {
        var dto = InvoiceMatchPresenter.MapLine(new InvoiceMatchLine(Guid.NewGuid(), 1, InvoiceMatchLineStatuses.Matched));

        Assert.Equal("[]", dto.Reasons);
    }

    [Fact]
    public void MapResolution_CopiesTheDecisionAndTheActorName()
    {
        var actor = Guid.NewGuid();
        var resolution = new InvoiceMatchResolution(Guid.NewGuid(), Guid.NewGuid(), "override", _harness.Now);
        resolution.Describe(InvoiceMatchStatuses.BlockedDiscrepancy, InvoiceMatchStatuses.OverrideApproved, "Agreed", actor, /*lang=json,strict*/ "{\"a\":1}");

        var dto = InvoiceMatchPresenter.MapResolution(resolution, "Anna");

        Assert.Equal(("override", InvoiceMatchStatuses.BlockedDiscrepancy, InvoiceMatchStatuses.OverrideApproved, "Agreed"), (dto.Action, dto.FromStatus, dto.ToStatus, dto.Reason));
        Assert.Equal(((Guid?)actor, "Anna", /*lang=json,strict*/ "{\"a\":1}", _harness.Now), (dto.ActorId, dto.ActorName, dto.Context, dto.ResolvedAt));
    }

    [Fact]
    public void MapResolution_AMissingContextIsAnEmptyArray()
    {
        var resolution = new InvoiceMatchResolution(Guid.NewGuid(), Guid.NewGuid(), "rematch", _harness.Now);
        resolution.Describe(InvoiceMatchStatuses.Matched, InvoiceMatchStatuses.Matched, null, null, null);

        var dto = InvoiceMatchPresenter.MapResolution(resolution, null);

        Assert.Equal("[]", dto.Context);
        Assert.Null(dto.ActorName);
    }

    [Fact]
    public void MapRule_CopiesTheSettingsOfTheRule()
    {
        var supplier = Guid.NewGuid();
        var rule = new InvoiceMatchToleranceRule(new ToleranceRuleSettings("Steel", ToleranceScopes.Supplier, supplier, "steel", InvoiceMatchTypes.ThreeWay, 5, 2m, 1m, 3m, 0.5m, "EUR", true, "Note"));

        var dto = InvoiceMatchPresenter.MapRule(rule);

        Assert.Equal(("Steel", ToleranceScopes.Supplier, (Guid?)supplier, "steel", InvoiceMatchTypes.ThreeWay, 5), (dto.Name, dto.Scope, dto.SupplierId, dto.ItemCategory, dto.MatchType, dto.Priority));
        Assert.Equal((2m, 1m, 3m, 0.5m, "EUR", true, "Note"), (dto.PriceTolerancePercent, dto.PriceToleranceAmount, dto.QuantityTolerancePercent, dto.QuantityToleranceAmount, dto.Currency, dto.IsActive, dto.Notes));
    }

    [Fact]
    public void Summarize_CountsTheStatusesTheBlockedAmountTheAutoMatchRateAndTheClearedGrIr()
    {
        var (supplier, order, _) = _data.AddOrder();
        var matched = _harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.Matched);
        var tolerated = _harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.WithinTolerance);
        var blocked = _harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.BlockedDiscrepancy);
        var credit = _harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.PendingCreditNote);
        matched.Recount(0, 30m);
        tolerated.Recount(0, 20m);
        blocked.Recount(1, 99m);

        var summary = InvoiceMatchPresenter.Summarize([matched, tolerated, blocked, credit]);

        Assert.Equal((4, 2, 50m, "50.00"), (summary.Total, summary.BlockedCount, summary.AutoMatchRate, summary.GrIrClearedAmount));
        Assert.Equal(1, summary.ByStatus[InvoiceMatchStatuses.Matched]);
        Assert.Equal(1, summary.ByStatus[InvoiceMatchStatuses.PendingCreditNote]);
        Assert.Equal(0, summary.ByStatus[InvoiceMatchStatuses.Resolved]);
        Assert.Equal("0.00", summary.BlockedAmount);
    }

    [Fact]
    public void Summarize_NoRunsIsAnEmptySummary()
    {
        var summary = InvoiceMatchPresenter.Summarize([]);

        Assert.Equal((0, 0, 0m, "0.00", "0.00"), (summary.Total, summary.BlockedCount, summary.AutoMatchRate, summary.BlockedAmount, summary.GrIrClearedAmount));
    }

    [Fact]
    public void ThePresenters_RejectMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => InvoiceMatchPresenter.MapRun(null!, null, (null, null), null));
        Assert.Throws<ArgumentNullException>(() => InvoiceMatchPresenter.MapLine(null!));
        Assert.Throws<ArgumentNullException>(() => InvoiceMatchPresenter.MapResolution(null!, null));
        Assert.Throws<ArgumentNullException>(() => InvoiceMatchPresenter.MapRule(null!));
        Assert.Throws<ArgumentNullException>(() => InvoiceMatchPresenter.Summarize(null!));
    }
}

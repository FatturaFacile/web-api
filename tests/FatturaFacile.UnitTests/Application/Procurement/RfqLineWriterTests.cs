// <copyright file="RfqLineWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqLineWriterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly Rfq _rfq = new("RFQ-1", "Tender");

    public RfqLineWriterTests()
    {
        _harness.Repository<Rfq>().Items.Add(_rfq);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task WriteAsync_AddsTheLinesInOrderWithTheirDetails()
    {
        var item = Guid.NewGuid();
        var requiredBy = new DateOnly(2027, 2, 1);
        var inputs = new List<RfqLineInput>
        {
            new() { Description = "Laptop", Quantity = 1.23456m, ItemId = item, CustomItemCode = " C-1 ", InternalSku = " SKU-1 ", TechnicalSpecifications = " 16 GB ", Uom = " BOX ", TargetUnitPrice = 99.99995m, RequestedDeliveryDate = requiredBy },
            new() { Description = "Mouse", Quantity = 2m },
        };

        await Writer().WriteAsync(_rfq, inputs, CancellationToken.None);

        var lines = _harness.Repository<RfqLine>().Items.OrderBy(l => l.LineNumber).ToList();
        Assert.Equal([1, 2], lines.Select(l => l.LineNumber));
        Assert.All(lines, l => Assert.Equal((_rfq.Id, _harness.Tenant), (l.RfqId, l.TenantId)));
        var first = lines[0];
        Assert.Equal(("Laptop", 1.2346m, item), (first.Description, first.Quantity, first.ItemId));
        Assert.Equal(("C-1", "SKU-1", "16 GB", "BOX"), (first.CustomItemCode, first.InternalSku, first.TechnicalSpecifications, first.Uom));
        Assert.Equal((100m, requiredBy), (first.TargetUnitPrice, first.RequiredByDate));
        var second = lines[1];
        Assert.Equal(("PCS", null, null), (second.Uom, second.TargetUnitPrice, second.RequiredByDate));
    }

    [Fact]
    public async Task WriteAsync_BooksTheQuantityOnTheRequisitionLinesTheyStandFor()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var source = _harness.AddRequisitionLine(requisition, quantity: 10m);

        await Writer().WriteAsync(_rfq, [new RfqLineInput { Description = "Chairs", Quantity = 4m, SourceRequisitionLineId = source.Id }], CancellationToken.None);

        Assert.Equal(source.Id, _harness.Repository<RfqLine>().Items.Single().PurchaseRequisitionLineId);
        Assert.Equal(4m, source.QuantityOrdered + source.QuantityQuoted);
        Assert.Equal(RequisitionStatuses.Sourcing, requisition.Status);
    }

    [Fact]
    public async Task WriteAsync_AddsUpTheQuantityOfLinesThatShareARequisitionLine()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var source = _harness.AddRequisitionLine(requisition, quantity: 10m);
        var inputs = new[]
        {
            new RfqLineInput { Description = "Chairs", Quantity = 4m, SourceRequisitionLineId = source.Id },
            new RfqLineInput { Description = "More chairs", Quantity = 5m, SourceRequisitionLineId = source.Id },
        };

        await Writer().WriteAsync(_rfq, inputs, CancellationToken.None);

        Assert.Equal(9m, source.QuantityQuoted);
    }

    [Fact]
    public async Task WriteAsync_RejectsASourceRequisitionLineThatDoesNotExist()
    {
        var inputs = new[]
        {
            new RfqLineInput { Description = "Laptop", Quantity = 1m },
            new RfqLineInput { Description = "Chairs", Quantity = 1m, SourceRequisitionLineId = Guid.NewGuid() },
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(_rfq, inputs, CancellationToken.None));

        Assert.Equal(["lines.1.source_requisition_line_id"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<RfqLine>().Items);
    }

    [Fact]
    public async Task WriteAsync_RejectsMoreThanTheRequisitionLineHasLeft()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var source = _harness.AddRequisitionLine(requisition, quantity: 3m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(_rfq, [new RfqLineInput { Description = "Chairs", Quantity = 4m, SourceRequisitionLineId = source.Id }], CancellationToken.None));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task ReplaceAsync_ReleasesTheOldQuantityAndBooksTheNewOne()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var source = _harness.AddRequisitionLine(requisition, quantity: 10m);
        await Writer().WriteAsync(_rfq, [new RfqLineInput { Description = "Chairs", Quantity = 4m, SourceRequisitionLineId = source.Id }], CancellationToken.None);
        var old = _harness.Repository<RfqLine>().Items.Single();

        await Writer().ReplaceAsync(_rfq, [new RfqLineInput { Description = "Better chairs", Quantity = 6m, SourceRequisitionLineId = source.Id }, new RfqLineInput { Description = "Desk", Quantity = 1m }], CancellationToken.None);

        var lines = _harness.Repository<RfqLine>().Items.OrderBy(l => l.LineNumber).ToList();
        Assert.DoesNotContain(old, lines);
        Assert.Equal(["Better chairs", "Desk"], lines.Select(l => l.Description));
        Assert.Equal(6m, source.QuantityQuoted);
        Assert.Equal(RequisitionStatuses.Sourcing, requisition.Status);
    }

    [Fact]
    public async Task ReplaceAsync_ReopensTheRequisitionWhenTheNewLinesLeaveItAlone()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var source = _harness.AddRequisitionLine(requisition, quantity: 10m);
        await Writer().WriteAsync(_rfq, [new RfqLineInput { Description = "Chairs", Quantity = 4m, SourceRequisitionLineId = source.Id }], CancellationToken.None);

        await Writer().ReplaceAsync(_rfq, [new RfqLineInput { Description = "Desk", Quantity = 1m }], CancellationToken.None);

        Assert.Equal(0m, source.QuantityQuoted);
        Assert.Equal(RequisitionStatuses.Approved, requisition.Status);
        Assert.Equal("Desk", Assert.Single(_harness.Repository<RfqLine>().Items).Description);
    }

    [Fact]
    public async Task ReplaceAsync_RejectsMissingArguments()
    {
        var writer = Writer();

        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.ReplaceAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.ReplaceAsync(_rfq, null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(_rfq, null!, CancellationToken.None));
    }

    private RfqLineWriter Writer() => _harness.Service<RfqLineWriter>();
}

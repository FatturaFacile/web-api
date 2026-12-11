// <copyright file="RmaErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class RmaErrorsTests
{
    [Fact]
    public void NotFoundError_CarriesItsCode() =>
        Assert.Equal(ReturnsErrors.RmaNotFound, ReturnsErrors.Rma().Code);

    [Fact]
    public void FieldErrors_NameTheirFieldAndCode()
    {
        Assert.Equal(("sales_order_id", ReturnsErrors.SalesOrderNotReturnable), (ReturnsErrors.OrderUnknown().Field, ReturnsErrors.OrderUnknown().Code));
        Assert.Equal(("lines.2.invoice_item_id", ReturnsErrors.LineSourceRequired), (ReturnsErrors.LineWithoutSource(2).Field, ReturnsErrors.LineWithoutSource(2).Code));
        Assert.Equal(("lines.1.reason_code", ReturnsErrors.ReasonUnknown, "nope"), (ReturnsErrors.UnknownLineReason(1, "nope").Field, ReturnsErrors.UnknownLineReason(1, "nope").Code, ReturnsErrors.UnknownLineReason(1, "nope").Parameters!["code"]));
        Assert.Equal(("status", ReturnsErrors.RmaLocked), (ReturnsErrors.Locked().Field, ReturnsErrors.Locked().Code));
        Assert.Equal(("lines", ReturnsErrors.NothingReceived), (ReturnsErrors.NothingArrived().Field, ReturnsErrors.NothingArrived().Code));
        Assert.Equal(("lines", "Router"), (ReturnsErrors.NoDisposition("Router").Field, ReturnsErrors.NoDisposition("Router").Parameters!["line"]));
        Assert.Equal(("lines", ReturnsErrors.InspectedExceeds), (ReturnsErrors.InspectedTooMuch("Router").Field, ReturnsErrors.InspectedTooMuch("Router").Code));
        Assert.Equal(("lines", ReturnsErrors.SupplierRequired), (ReturnsErrors.NoSupplier("Router").Field, ReturnsErrors.NoSupplier("Router").Code));
        Assert.Equal(("credit_note_reference", ReturnsErrors.CreditNoteReferenceRequired), (ReturnsErrors.NoCreditNoteReference().Field, ReturnsErrors.NoCreditNoteReference().Code));
        Assert.Equal(("warehouse_id", ReturnsErrors.NoStockBin), (ReturnsErrors.WarehouseWithoutBin().Field, ReturnsErrors.WarehouseWithoutBin().Code));
    }

    [Fact]
    public void QuantityError_ReportsWhatIsAvailable()
    {
        var error = ReturnsErrors.TooMuchReturned(0, 1.5m, "Router");

        Assert.Equal(("lines.0.quantity", ReturnsErrors.QuantityExceeds, "1.5", "Router"), (error.Field, error.Code, error.Parameters!["available"], error.Parameters["line"]));
    }

    [Fact]
    public void LineInput_BuildsItsDraftAndAPricedLineBuildsItsEntity()
    {
        var item = Guid.NewGuid();
        var input = new RmaLineInput
        {
            InvoiceItemId = new Optional<Guid?>(item),
            Quantity = new Optional<decimal?>(2m),
            SerialNumber = new Optional<string?>("SN"),
            LotNumber = new Optional<string?>("LOT"),
            ReasonCode = new Optional<string?>("other"),
        };
        var empty = new RmaLineInput().ToDraft();
        var draft = input.ToDraft();
        var tenant = Guid.NewGuid();
        var rma = Guid.NewGuid();
        var product = Guid.NewGuid();

        var line = new PreparedRmaLine(item, null, product, "Router", 2m, 90m, "SN", "LOT", "other").ToLine(rma, tenant);

        Assert.Equal((item, null, 2m, "SN", "LOT", "other"), (draft.InvoiceItemId, draft.SalesOrderItemId, draft.Quantity, draft.SerialNumber, draft.LotNumber, draft.ReasonCode));
        Assert.Equal((null, 0m), (empty.InvoiceItemId, empty.Quantity));
        Assert.Equal((rma, tenant, product, item, 90m, "SN"), (line.RmaId, line.TenantId, line.ProductId, line.InvoiceItemId, line.UnitPrice, line.SerialNumber));
    }

    [Fact]
    public void LineView_CopiesTheLine()
    {
        var line = new RmaLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 3m, 10m);
        line.RecordReceipt(2m);
        line.RecordInspection(2m, RmaDispositions.Scrap, null, "Cracked", null, null);

        var view = RmaLineDto.From(line);

        Assert.Equal((line.Id, "Router", 3m, 2m, 2m, RmaDispositions.Scrap, "Cracked"), (view.Id, view.Description, view.Quantity, view.QuantityReceived, view.QuantityInspected, view.Disposition, view.InspectionNotes));
        _ = Assert.Throws<ArgumentNullException>(() => RmaLineDto.From(null!));
    }

    [Fact]
    public void Numbering_FollowsTheLastNumberOfTheYear() =>
        Assert.Equal("RMA-2026-0003", ReturnsNumbering.Following("RMA-2026-", ["RMA-2026-0002", "RMA-2026-0001"]));
}

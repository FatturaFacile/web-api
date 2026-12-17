// <copyright file="CreateRfqCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateRfqCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CreatesTheDraftWithItsLinesAndInvitations()
    {
        var supplier = _harness.AddOrderableSupplier();

        var rfq = await _harness.CreateDraftAsync(supplier.Id);

        Assert.Equal(RfqStatuses.Draft, rfq.Status);
        Assert.StartsWith("RFQ-2026-", rfq.RfqNumber, StringComparison.Ordinal);
        Assert.Equal((1, 1), (rfq.Lines!.Count, rfq.Invitations!.Count));
        Assert.Equal(_harness.Tenant, _harness.Repository<Rfq>().Items.Single().TenantId);
        Assert.Single(_harness.Repository<RfqLine>().Items);
        Assert.Equal(supplier.Id, Assert.Single(_harness.Repository<RfqInvitation>().Items).SupplierId);
        Assert.Contains(_harness.Events, e => e.DocumentId == rfq.Id);
    }

    [Fact]
    public async Task Handle_DefaultsTheCurrencyAndTheWeights()
    {
        var supplier = _harness.AddOrderableSupplier();

        var rfq = await _harness.CreateDraftAsync(supplier.Id);

        Assert.Equal("EUR", rfq.CurrencyCode);
        Assert.Equal(60, rfq.EvaluationWeights["price_weight"]);
        Assert.False(rfq.SealedBidding);
    }

    [Fact]
    public async Task Handle_UsesTheEndOfTheResponseDayWhenOnlyADateIsGiven()
    {
        var supplier = _harness.AddOrderableSupplier();

        var rfq = await _harness.Send(new CreateRfqCommand
        {
            Title = "By date",
            Currency = "chf",
            ResponseDeadline = new DateOnly(2026, 12, 24),
            SealedBidding = true,
            SupplierIds = [supplier.Id],
            Lines = [new RfqLineInput { Description = "Chairs", Quantity = 1m }],
        });

        Assert.Equal(new DateTime(2026, 12, 24, 23, 59, 59, DateTimeKind.Utc), rfq.SubmissionDeadline);
        Assert.Equal("CHF", rfq.CurrencyCode);
        Assert.True(rfq.SealedBidding);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownSupplier()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.CreateDraftAsync(Guid.NewGuid()));

        Assert.Equal(["supplier_ids.0"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<Rfq>().Items);
    }

    [Fact]
    public async Task Handle_RejectsASupplierWhoseMandatoryDocumentExpired()
    {
        var supplier = _harness.AddOrderableSupplier();
        _ = _harness.AddDocument(supplier.Id, expires: "2026-11-01", mandatory: true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.CreateDraftAsync(supplier.Id));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownRequisition()
    {
        var supplier = _harness.AddOrderableSupplier();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CreateRfqCommand
        {
            Title = "From nothing",
            SubmissionDeadline = _harness.Now.AddDays(5),
            PurchaseRequisitionId = Guid.NewGuid(),
            SupplierIds = [supplier.Id],
        }));

        Assert.Equal(["purchase_requisition_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsARequestWithoutLines()
    {
        var supplier = _harness.AddOrderableSupplier();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CreateRfqCommand
        {
            Title = "Empty",
            SubmissionDeadline = _harness.Now.AddDays(5),
            SupplierIds = [supplier.Id],
        }));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<CreateRfqCommand, RfqDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}

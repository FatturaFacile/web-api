// <copyright file="UpdateRfqCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateRfqCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ChangesEveryFieldThatWasSent()
    {
        var supplier = _harness.AddOrderableSupplier("SUP-1");
        var added = _harness.AddOrderableSupplier("SUP-2");
        var draft = await _harness.CreateDraftAsync(supplier.Id);
        var deadline = _harness.Now.AddDays(20);
        var costCenter = Guid.NewGuid();

        var dto = await _harness.Send(new UpdateRfqCommand(draft.Id)
        {
            Title = new Optional<string?>("  New title "),
            Description = "Details",
            Currency = new Optional<string?>(" chf "),
            Incoterms = "DAP",
            SubmissionDeadline = new Optional<DateTime?>(deadline),
            ExpectedDeliveryDate = new DateOnly(2027, 3, 1),
            EvaluationWeights = new RfqWeightsInput(50, 30, 10, 10),
            SealedBidding = true,
            CostCenterId = costCenter,
            Notes = "Urgent",
            SupplierIds = [added.Id],
            Lines = [new RfqLineInput { Description = "Chairs", Quantity = 4m }, new RfqLineInput { Description = "Desks", Quantity = 2m }],
        });

        Assert.Equal(("New title", "Details", "CHF", "DAP"), (dto.Title, dto.Description, dto.CurrencyCode, dto.Incoterms));
        Assert.Equal(deadline, dto.SubmissionDeadline);
        Assert.Equal((new DateOnly(2027, 3, 1), true, costCenter, "Urgent"), (dto.ExpectedDeliveryDate, dto.SealedBidding, dto.CostCenterId, dto.Notes));
        Assert.Equal(50, dto.EvaluationWeights["price_weight"]);
        Assert.Equal(10, dto.EvaluationWeights["payment_terms_weight"]);
        Assert.Equal(["Chairs", "Desks"], dto.Lines!.Select(l => l.Description));
        Assert.Equal(added.Id, Assert.Single(dto.Invitations!).SupplierId);
        Assert.Equal(RfqStatuses.Draft, dto.Status);
        Assert.Single(_harness.Repository<RfqInvitation>().Items);
        Assert.Equal(2, _harness.Repository<RfqLine>().Items.Count);
    }

    [Fact]
    public async Task Handle_KeepsTheFieldsThatWereNotSent()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);

        var dto = await _harness.Send(new UpdateRfqCommand(draft.Id) { Description = "Only this" });

        Assert.Equal(("Only this", draft.Title, "EUR"), (dto.Description, dto.Title, dto.CurrencyCode));
        Assert.Equal(draft.SubmissionDeadline, dto.SubmissionDeadline);
        Assert.Equal(60, dto.EvaluationWeights["price_weight"]);
        Assert.False(dto.SealedBidding);
        Assert.Single(dto.Lines!);
        Assert.Equal(supplier.Id, Assert.Single(dto.Invitations!).SupplierId);
    }

    [Fact]
    public async Task Handle_RecordsTheUpdate()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);

        _ = await _harness.Send(new UpdateRfqCommand(draft.Id));

        Assert.Contains(_harness.Events, e => e.DocumentId == draft.Id && string.Equals(e.Name, "updated", StringComparison.Ordinal));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Handle_RefusesAnRfqThatIsNoLongerADraft()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);
        _ = await _harness.Send(new PublishRfqCommand(draft.Id));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new UpdateRfqCommand(draft.Id) { Notes = "late" }));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesAnEmptySupplierList()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new UpdateRfqCommand(draft.Id) { SupplierIds = [] }));

        Assert.Equal(["supplier_ids"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesALineThatNamesAnUnknownRequisitionLine()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new UpdateRfqCommand(draft.Id)
        {
            Lines = [new RfqLineInput { Description = "Chairs", Quantity = 1m, SourceRequisitionLineId = Guid.NewGuid() }],
        }));

        Assert.Equal(["lines.0.source_requisition_line_id"], error.Errors.Keys);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateRfqCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<UpdateRfqCommand, RfqDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}

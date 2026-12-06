// <copyright file="RecordLegacyQuoteCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecordLegacyQuoteCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private Supplier _supplier = null!;
    private Rfq _rfq = null!;
    private RfqLine _line = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_StoresTheQuoteWithItsLinesAndTotals()
    {
        await SeedAsync();
        var second = _harness.AddRfqLine(_rfq);

        var dto = await _harness.Send(new RecordLegacyQuoteCommand(_rfq.Id)
        {
            SupplierId = _supplier.Id,
            QuoteReference = "  Q-77 ",
            QuoteDate = new DateOnly(2026, 12, 5),
            ValidUntil = new DateOnly(2027, 1, 5),
            LeadTimeDays = 9,
            Notes = " fast ",
            Lines =
            [
                new RfqLegacyQuoteLineInput { RfqLineId = _line.Id, UnitPrice = 12.34567m, TaxRate = 10m, LeadTimeDays = 4 },
                new RfqLegacyQuoteLineInput { RfqLineId = second.Id, UnitPrice = 2m, Quantity = 7m },
            ],
        });

        Assert.Equal((_rfq.Id, _supplier.Id, "Q-77", new DateOnly(2026, 12, 5)), (dto.RfqId, dto.SupplierId, dto.QuoteReference, dto.QuoteDate));
        Assert.Equal((new DateOnly(2027, 1, 5), "EUR", 9, InvitationStatuses.BidReceived), (dto.ValidUntil, dto.Currency, dto.LeadTimeDays, dto.Status));
        Assert.Equal("75.73", dto.TotalAmount);
        Assert.Equal(2, dto.Lines.Count);
        var first = dto.Lines[0];
        Assert.Equal((_line.Id, "5.0000", "12.3457", "10.00", "61.73", 4), (first.RfqLineId, first.Quantity, first.UnitPrice, first.TaxRate, first.LineTotal, first.LeadTimeDays));
        var other = dto.Lines[1];
        Assert.Equal((second.Id, "7.0000", "2.0000", "22.00", "14.00", 9), (other.RfqLineId, other.Quantity, other.UnitPrice, other.TaxRate, other.LineTotal, other.LeadTimeDays));
        var bid = Assert.Single(_harness.Repository<RfqBid>().Items);
        Assert.Equal((_harness.Tenant, 30, 1m), (bid.TenantId, bid.PaymentTermsDays, bid.ExchangeRateToRfq));
        Assert.Equal((75.73m, 75.73m), (bid.TotalAmount, bid.TotalNetAmount));
        Assert.Equal("fast", bid.Notes);
        Assert.Equal(2, _harness.Repository<RfqBidLine>().Items.Count);
    }

    [Fact]
    public async Task Handle_MarksTheInvitationRespondedAndRecordsTheQuote()
    {
        await SeedAsync();

        _ = await _harness.Send(Command());

        var invitation = _harness.InvitationOf(_supplier);
        Assert.Equal((InvitationStatuses.Responded, _harness.Now), (invitation.Status, invitation.RespondedAt));
        Assert.Contains(_harness.Events, e => e.DocumentId == _rfq.Id && string.Equals(e.Name, "quote_recorded", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_QuotesZeroForALineWithoutAPriceAndDatesTheQuoteToday()
    {
        await SeedAsync();

        var dto = await _harness.Send(new RecordLegacyQuoteCommand(_rfq.Id)
        {
            SupplierId = _supplier.Id,
            Lines = [new RfqLegacyQuoteLineInput { RfqLineId = _line.Id }],
        });

        Assert.Equal(_harness.Today, dto.QuoteDate);
        Assert.Equal("0.00", dto.TotalAmount);
        Assert.Null(dto.QuoteReference);
        Assert.Null(dto.LeadTimeDays);
        Assert.Equal(("5.0000", "0.0000", "0.00"), (dto.Lines[0].Quantity, dto.Lines[0].UnitPrice, dto.Lines[0].LineTotal));
    }

    [Fact]
    public async Task Handle_AcceptsAQuoteOnTheLastDayOfTheResponseDeadline()
    {
        await SeedAsync();

        var dto = await _harness.Send(Command() with { QuoteDate = _rfq.ResponseDeadline });

        Assert.Equal(_rfq.ResponseDeadline, dto.QuoteDate);
    }

    [Fact]
    public async Task Handle_AcceptsALegacyIssuedRfq()
    {
        _supplier = _harness.AddOrderableSupplier();
        _ = await _harness.CreateDraftAsync(_supplier.Id);
        _rfq = _harness.TheRfq();
        _rfq.Issue(_harness.Today);
        _line = _harness.Repository<RfqLine>().Items.Single();

        var dto = await _harness.Send(Command());

        Assert.Equal(InvitationStatuses.BidReceived, dto.Status);
    }

    [Theory]
    [InlineData(RfqStatuses.Draft)]
    [InlineData(RfqStatuses.Cancelled)]
    [InlineData(RfqStatuses.Awarded)]
    [InlineData(RfqStatuses.UnderEvaluation)]
    public async Task Handle_RefusesAnRfqThatIsNotTakingQuotes(string status)
    {
        await SeedAsync();
        ProcurementHarness.SetProperty(_rfq, nameof(Rfq.Status), status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command()));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesASupplierThatWasNotInvited()
    {
        await SeedAsync();
        var stranger = _harness.AddOrderableSupplier("SUP-9");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command() with { SupplierId = stranger.Id }));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesARequestWithoutASupplier()
    {
        await SeedAsync();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command() with { SupplierId = null }));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesASecondQuoteOfTheSameSupplier()
    {
        await SeedAsync();
        _ = await _harness.Send(Command());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command()));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
        Assert.Single(_harness.Repository<RfqBid>().Items);
    }

    [Fact]
    public async Task Handle_RefusesAQuoteThatArrivedAfterTheResponseDeadline()
    {
        await SeedAsync();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command() with { QuoteDate = _rfq.ResponseDeadline.AddDays(1) }));

        Assert.Equal(["quote_date"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesALineOfAnotherRfq()
    {
        await SeedAsync();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command() with
        {
            Lines = [new RfqLegacyQuoteLineInput { RfqLineId = _line.Id, UnitPrice = 1m }, new RfqLegacyQuoteLineInput { RfqLineId = Guid.NewGuid(), UnitPrice = 1m }],
        }));

        Assert.Equal(["lines.1.rfq_line_id"], error.Errors.Keys);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RecordLegacyQuoteCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<RecordLegacyQuoteCommand, RfqLegacyQuoteDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private RecordLegacyQuoteCommand Command() => new(_rfq.Id)
    {
        SupplierId = _supplier.Id,
        Lines = [new RfqLegacyQuoteLineInput { RfqLineId = _line.Id, UnitPrice = 10m }],
    };

    private async Task SeedAsync()
    {
        _supplier = _harness.AddOrderableSupplier();
        _rfq = await _harness.PublishRfqAsync(_supplier);
        _line = _harness.Repository<RfqLine>().Items.Single();
    }
}

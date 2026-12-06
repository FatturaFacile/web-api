// <copyright file="RfqBidWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqBidWriterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private Tenant _tenant = null!;
    private Supplier _supplier = null!;
    private Rfq _rfq = null!;
    private RfqLine _first = null!;
    private RfqLine _second = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task LoadAsync_ReadsTheLinesOfTheRfqAndNoBidForANewSupplier()
    {
        await SeedAsync();

        var target = await Writer().LoadAsync(Session(), CancellationToken.None);

        Assert.Equal(new[] { _first.Id, _second.Id }.Order(), target.Lines.Select(l => l.Id).Order());
        Assert.Null(target.Existing);
    }

    [Fact]
    public async Task LoadAsync_FindsTheBidTheSupplierAlreadyHas()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidDraft, new RfqQuote(_first, 10m, 3));

        var target = await Writer().LoadAsync(Session(), CancellationToken.None);

        Assert.Same(bid, target.Existing);
    }

    [Fact]
    public async Task WriteAsync_StoresTheHeaderTheLinesAndTheTotalsOfANewFinalBid()
    {
        await SeedAsync();
        var now = _harness.Now.AddHours(2);
        var promised = new DateOnly(2027, 1, 15);
        var command = new SubmitRfqBidCommand(null)
        {
            QuoteReference = " Q-1 ",
            Currency = "eur",
            ExchangeRateToRfq = 1.2345678m,
            PaymentTermsDays = 45,
            Incoterms = " DAP ",
            ShippingCost = 10m,
            CustomsDutyPercent = 5m,
            InsuranceCost = 2m,
            OtherLandedCharges = 3m,
            ValidUntil = new DateOnly(2027, 2, 1),
            GeneralNotes = " note ",
            IpAddress = "10.0.0.1",
            UserAgent = "test-agent",
            Lines =
            [
                new RfqBidLineInput { RfqLineId = _first.Id, UnitPrice = 10m, DiscountPercent = 10m, LeadTimeDays = 7, PromisedDeliveryDate = promised, SupplierNotes = " n ", TaxRate = 10m },
                new RfqBidLineInput { RfqLineId = _second.Id, IsNoBid = true, LeadTimeDays = 99 },
            ],
        };

        var bid = await Writer().WriteAsync(Session(), command, Lines(), null, now, CancellationToken.None);

        Assert.Same(bid, Assert.Single(_harness.Repository<RfqBid>().Added));
        Assert.Equal((_rfq.Id, _supplier.Id, _harness.InvitationOf(_supplier).Id, _tenant.Id), (bid.RfqId, bid.SupplierId, bid.InvitationId, bid.TenantId));
        Assert.Equal((InvitationStatuses.BidSubmittedStatus, now), (bid.Status, bid.SubmittedAt));
        Assert.Equal(("Q-1", DateOnly.FromDateTime(now), new DateOnly(2027, 2, 1), "EUR", 1.234568m), (bid.QuoteReference, bid.QuoteDate, bid.ValidUntil, bid.Currency, bid.ExchangeRateToRfq));
        Assert.Equal((45, "DAP", 10m, 5m, 2m, 3m), (bid.PaymentTermsDays, bid.Incoterms, bid.ShippingCost, bid.CustomsDutyPercent, bid.InsuranceCost, bid.OtherLandedCharges));
        Assert.Equal((7, "note", "10.0.0.1", "test-agent"), (bid.LeadTimeDays, bid.Notes, bid.SubmittedIpAddress, bid.SubmittedUserAgent));
        Assert.Equal((45m, 62.85m), (bid.TotalNetAmount, bid.TotalLandedCost));
        Assert.True(bid.FinancingCost < 0m);
        Assert.Equal(bid.TotalLandedCost + bid.FinancingCost, bid.TotalCostOfOwnership);
        var quoted = LinesOf(bid).Single(l => l.RfqLineId == _first.Id);
        Assert.Equal((5m, 10m, 10m, 9m, 45m), (quoted.Quantity, quoted.UnitPrice, quoted.DiscountPercent, quoted.NetUnitPrice, quoted.LineTotalNet));
        Assert.Equal((10m, 7, promised, "n", false), (quoted.TaxRate, quoted.LeadTimeDays, quoted.PromisedDeliveryDate, quoted.SupplierNotes, quoted.IsNoBid));
        var declined = LinesOf(bid).Single(l => l.RfqLineId == _second.Id);
        Assert.Equal((true, 3m, 0m, 0m, 0m), (declined.IsNoBid, declined.Quantity, declined.UnitPrice, declined.NetUnitPrice, declined.LineTotalNet));
        Assert.Equal((22m, 99, null), (declined.TaxRate, declined.LeadTimeDays ?? -1, declined.PromisedDeliveryDate));
    }

    [Fact]
    public async Task WriteAsync_KeepsADraftWithoutSubmissionTime()
    {
        await SeedAsync();

        var bid = await Writer().WriteAsync(Session(), Command(action: SubmitRfqBidCommand.DraftAction), Lines(), null, _harness.Now, CancellationToken.None);

        Assert.Equal((InvitationStatuses.BidDraft, null), (bid.Status, bid.SubmittedAt));
    }

    [Fact]
    public async Task WriteAsync_AppliesTheDefaultsOfAnEmptyHeader()
    {
        await SeedAsync();

        var bid = await Writer().WriteAsync(Session(), Command(), Lines(), null, _harness.Now, CancellationToken.None);

        Assert.Equal(("EUR", 1m, 30, null), (bid.Currency, bid.ExchangeRateToRfq, bid.PaymentTermsDays, bid.Incoterms));
        Assert.Equal((0m, 0m, 0m, 0m), (bid.ShippingCost, bid.CustomsDutyPercent, bid.InsuranceCost, bid.OtherLandedCharges));
        Assert.Null(bid.LeadTimeDays);
        Assert.Null(bid.QuoteReference);
        Assert.Null(bid.QuoteAttachmentPath);
    }

    [Fact]
    public async Task WriteAsync_LooksUpTheRateWhenTheSupplierNamesNone()
    {
        await SeedAsync();
        _harness.Repository<ExchangeRate>().Items.Add(new ExchangeRate("USD", "EUR", new DateOnly(2026, 11, 1), 0.9m));

        var bid = await Writer().WriteAsync(Session(), Command() with { Currency = " usd ", ExchangeRateToRfq = 0m }, Lines(), null, _harness.Now, CancellationToken.None);

        Assert.Equal(("USD", 0.9m), (bid.Currency, bid.ExchangeRateToRfq));
    }

    [Fact]
    public async Task WriteAsync_NeverStoresNegativePaymentTermsOrLeadTimes()
    {
        await SeedAsync();
        var command = Command() with
        {
            PaymentTermsDays = -5,
            Lines = [new RfqBidLineInput { RfqLineId = _first.Id, UnitPrice = 10m, LeadTimeDays = -3 }],
        };

        var bid = await Writer().WriteAsync(Session(), command, Lines(), null, _harness.Now, CancellationToken.None);

        Assert.Equal((0, 0), (bid.PaymentTermsDays, bid.LeadTimeDays));
        Assert.Equal(0, Assert.Single(LinesOf(bid)).LeadTimeDays);
    }

    [Theory]
    [InlineData(InvitationStatuses.BidSubmittedStatus, InvitationStatuses.BidRevised)]
    [InlineData(InvitationStatuses.BidRevised, InvitationStatuses.BidRevised)]
    [InlineData(InvitationStatuses.BidReceived, InvitationStatuses.BidRevised)]
    [InlineData(InvitationStatuses.BidDraft, InvitationStatuses.BidSubmittedStatus)]
    public async Task WriteAsync_MarksTheSubmissionOverAnExistingBidAsARevisionOnlyWhenItWasSubmitted(string existingStatus, string expected)
    {
        await SeedAsync();
        var existing = _harness.AddBid(_rfq, _supplier, existingStatus, new RfqQuote(_first, 10m, 3));

        var bid = await Writer().WriteAsync(Session(), Command(), Lines(), existing, _harness.Now, CancellationToken.None);

        Assert.Equal(expected, bid.Status);
    }

    [Fact]
    public async Task WriteAsync_ReplacesTheLinesOfAnExistingBidInsteadOfAddingAnotherBid()
    {
        await SeedAsync();
        var existing = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 10m, 3));
        var old = LinesOf(existing).Single();
        var added = _harness.Repository<RfqBid>().Added.Count;
        var command = Command() with
        {
            Lines =
            [
                new RfqBidLineInput { RfqLineId = _first.Id, UnitPrice = 20m },
                new RfqBidLineInput { RfqLineId = _second.Id, UnitPrice = 5m },
            ],
        };

        var bid = await Writer().WriteAsync(Session(), command, Lines(), existing, _harness.Now, CancellationToken.None);

        Assert.Same(existing, bid);
        Assert.Single(_harness.Repository<RfqBid>().Items);
        Assert.Equal(added, _harness.Repository<RfqBid>().Added.Count);
        Assert.DoesNotContain(old, _harness.Repository<RfqBidLine>().Items);
        Assert.Equal(2, LinesOf(bid).Count);
        Assert.Equal(115m, bid.TotalNetAmount);
    }

    [Fact]
    public async Task WriteAsync_StoresTheQuoteDocumentOfTheBid()
    {
        await SeedAsync();
        byte[] content = [1, 2, 3, 4];
        var command = Command() with { QuoteAttachment = new RfqFile("my quote.pdf", "application/pdf", content) };

        var bid = await Writer().WriteAsync(Session(), command, Lines(), null, _harness.Now, CancellationToken.None);

        Assert.Equal("my_quote.pdf", bid.QuoteAttachmentFileName);
        var prefix = RfqFileStorage.DirectoryOf(_tenant.Id, _rfq.Id, bid.Id) + "/";
        Assert.StartsWith(prefix, bid.QuoteAttachmentPath, StringComparison.Ordinal);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(content)), bid.QuoteAttachmentSha256);
        Assert.Equal(content, _harness.Files.Files[bid.QuoteAttachmentPath!]);
    }

    [Fact]
    public async Task WriteAsync_RejectsMissingArguments()
    {
        await SeedAsync();
        var writer = Writer();

        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(null!, Command(), Lines(), null, _harness.Now, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(Session(), null!, Lines(), null, _harness.Now, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(Session(), Command(), null!, null, _harness.Now, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.LoadAsync(null!, CancellationToken.None));
    }

    private static SubmitRfqBidCommand BareCommand(string? action) => new(null) { Action = action };

    private SubmitRfqBidCommand Command(string? action = null) => BareCommand(action) with
    {
        Lines = [new RfqBidLineInput { RfqLineId = _first.Id, UnitPrice = 10m }],
    };

    private List<RfqLine> Lines() => [.. _harness.Repository<RfqLine>().Items];

    private List<RfqBidLine> LinesOf(RfqBid bid) => [.. _harness.Repository<RfqBidLine>().Items.Where(l => l.SupplierQuoteId == bid.Id)];

    private RfqBidWriter Writer() => _harness.Service<RfqBidWriter>();

    private RfqPortalSession Session() => new(_harness.InvitationOf(_supplier), _rfq, _tenant);

    private async Task SeedAsync()
    {
        _tenant = _harness.UseTenantRecord("EUR");
        _supplier = _harness.AddOrderableSupplier();
        _rfq = await _harness.PublishRfqAsync(_supplier);
        _first = _harness.Repository<RfqLine>().Items.Single();
        _second = _harness.AddRfqLine(_rfq);
    }
}

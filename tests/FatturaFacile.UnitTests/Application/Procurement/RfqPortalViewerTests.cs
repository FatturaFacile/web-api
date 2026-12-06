// <copyright file="RfqPortalViewerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqPortalViewerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private Tenant _tenant = null!;
    private Supplier _supplier = null!;
    private Rfq _rfq = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task PresentAsync_ShowsTheRfqItsLinesAndTheVisibleAttachments()
    {
        await SeedAsync();
        var requiredBy = new DateOnly(2027, 2, 1);
        var first = _harness.Repository<RfqLine>().Items.Single();
        first.SetDetails(new RfqLineDetails(null, null, null, "SKU-1", "16 GB", "BOX", 100m, requiredBy));
        var second = _harness.AddRfqLine(_rfq);
        second.SetDetails(new RfqLineDetails(null, null, "CUST-2", "SKU-2", null, "PCS", null, null));
        var visible = AddAttachment("spec.pdf", visible: true);
        var other = AddAttachment("terms.pdf", visible: true);
        _ = AddAttachment("internal.pdf", visible: false);

        var dto = await ViewerAsync(null);

        var rfq = dto.Rfq;
        Assert.Equal((_rfq.Id, _rfq.RfqNumber, _rfq.Title, _rfq.Status), (rfq.Id, rfq.RfqNumber, rfq.Title, rfq.Status));
        Assert.Equal(("EUR", _rfq.EffectiveDeadline(), _rfq.SealedBidding), (rfq.CurrencyCode, rfq.SubmissionDeadline, rfq.SealedBidding));
        Assert.Equal([1, 2], rfq.Lines.Select(l => l.LineNumber));
        var line = rfq.Lines[0];
        Assert.Equal((first.Id, "SKU-1", "Laptop", "16 GB", "5.0000", "BOX", requiredBy), (line.Id, line.ItemCode, line.Description, line.TechnicalSpecifications, line.Quantity, line.UnitOfMeasure, line.RequestedDeliveryDate));
        Assert.Equal(("CUST-2", "Mouse", "3.0000", "PCS"), (rfq.Lines[1].ItemCode, rfq.Lines[1].Description, rfq.Lines[1].Quantity, rfq.Lines[1].UnitOfMeasure));
        Assert.Equal(2, rfq.Attachments.Count);
        Assert.Equal(["spec.pdf", "terms.pdf"], rfq.Attachments.Select(a => a.FileName).Order(StringComparer.Ordinal));
        var shown = rfq.Attachments.Single(a => a.Id == visible.Id);
        Assert.Equal((visible.MimeType, visible.FileSizeBytes), (shown.MimeType, shown.FileSizeBytes));
        Assert.Contains(rfq.Attachments, a => a.Id == other.Id);
    }

    [Fact]
    public async Task PresentAsync_NamesTheBuyerAndTheInvitation()
    {
        await SeedAsync();
        _tenant.SetFiscalIdentifiers(null, "IT12345678901", null);
        var invitation = _harness.InvitationOf(_supplier);

        var dto = await ViewerAsync(null);

        Assert.Equal((_tenant.LegalName, _tenant.Country, _tenant.VatNumber), (dto.BuyerCompany.Name, dto.BuyerCompany.Country, dto.BuyerCompany.VatNumber));
        Assert.Equal((invitation.Id, _supplier.Id, _supplier.CompanyName, InvitationStatuses.Sent), (dto.Invitation.Id, dto.Invitation.SupplierId, dto.Invitation.SupplierName, dto.Invitation.Status));
        Assert.Equal((invitation.TokenExpiresAt, invitation.FirstViewedAt, invitation.SubmittedAt, invitation.DeclinedReason), (dto.Invitation.TokenExpiresAt, dto.Invitation.FirstViewedAt, dto.Invitation.SubmittedAt, dto.Invitation.DeclinedReason));
    }

    [Fact]
    public async Task PresentAsync_NamesTheBuyerAfterItsTradingNameWithoutALegalName()
    {
        await SeedAsync();
        ProcurementHarness.SetProperty(_tenant, nameof(Tenant.LegalName), " ");

        var dto = await ViewerAsync(null);

        Assert.Equal(_tenant.Name, dto.BuyerCompany.Name);
    }

    [Fact]
    public async Task PresentAsync_OffersTheBidOfTheSupplierWhenThereIsOne()
    {
        await SeedAsync();
        var line = _harness.Repository<RfqLine>().Items.Single();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidDraft, new RfqQuote(line, 90m, 5));

        var dto = await ViewerAsync(null);

        Assert.NotNull(dto.Bid);
        Assert.Equal((bid.Id, _supplier.Id, InvitationStatuses.BidDraft), (dto.Bid.Id, dto.Bid.SupplierId, dto.Bid.Status));
    }

    [Fact]
    public async Task PresentAsync_OffersNoBidWithoutOne()
    {
        await SeedAsync();

        Assert.Null((await ViewerAsync(null)).Bid);
    }

    [Theory]
    [InlineData(" fr ", "fr")]
    [InlineData("pt", "pt")]
    [InlineData(null, "de")]
    [InlineData("", "de")]
    [InlineData("   ", "de")]
    public async Task PresentAsync_PicksTheRequestedLanguageElseTheOneOfTheSupplier(string? requested, string expected)
    {
        await SeedAsync();

        Assert.Equal(expected, (await ViewerAsync(requested)).PreferredLocale);
    }

    [Fact]
    public async Task PresentAsync_FallsBackToEnglishWhenTheSupplierIsGone()
    {
        await SeedAsync();
        _ = _harness.Repository<Supplier>().Items.Remove(_supplier);

        var dto = await ViewerAsync(null);

        Assert.Equal("en", dto.PreferredLocale);
        Assert.Null(dto.Invitation.SupplierName);
    }

    [Fact]
    public async Task PresentAsync_IsOpenForBidsUntilTheDeadlineIncluded()
    {
        await SeedAsync();

        var early = await ViewerAsync(null);
        _harness.Now = _rfq.EffectiveDeadline();
        var atDeadline = await ViewerAsync(null);
        _harness.Now = _rfq.EffectiveDeadline().AddSeconds(1);
        var late = await ViewerAsync(null);

        Assert.Equal((true, true), (early.IsOpen, early.CanSubmit));
        Assert.Equal((true, true), (atDeadline.IsOpen, atDeadline.CanSubmit));
        Assert.Equal((false, false), (late.IsOpen, late.CanSubmit));
    }

    [Fact]
    public async Task PresentAsync_IsClosedOnceTheRfqIsNoLongerOpenForBidding()
    {
        await SeedAsync();
        _rfq.Cancel();

        var dto = await ViewerAsync(null);

        Assert.Equal((false, false), (dto.IsOpen, dto.CanSubmit));
    }

    [Fact]
    public async Task PresentAsync_DoesNotLetADecliningSupplierSubmit()
    {
        await SeedAsync();
        _harness.InvitationOf(_supplier).Decline("busy", _harness.Now);

        var dto = await ViewerAsync(null);

        Assert.Equal((true, false), (dto.IsOpen, dto.CanSubmit));
        Assert.Equal("busy", dto.Invitation.DeclinedReason);
    }

    [Fact]
    public Task PresentAsync_RejectsAMissingSession() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<RfqPortalViewer>().PresentAsync(null!, null, CancellationToken.None));

    private async Task SeedAsync()
    {
        _tenant = _harness.UseTenantRecord("EUR");
        _supplier = _harness.AddOrderableSupplier();
        _rfq = await _harness.PublishRfqAsync(_supplier);
    }

    private Task<RfqPortalDto> ViewerAsync(string? locale) =>
        _harness.Service<RfqPortalViewer>().PresentAsync(new RfqPortalSession(_harness.InvitationOf(_supplier), _rfq, _tenant), locale, CancellationToken.None);

    private RfqAttachment AddAttachment(string fileName, bool visible)
    {
        var attachment = new RfqAttachment(_rfq.Id, fileName, "application/pdf", 1234, "rfq-attachments/" + fileName, "abc");
        attachment.AssignTenant(_harness.Tenant);
        attachment.SetVisibility(visible);
        _harness.Repository<RfqAttachment>().Items.Add(attachment);
        return attachment;
    }
}

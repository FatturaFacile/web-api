// <copyright file="OwnRfqDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Opens the requests of the signed-in supplier. Every read starts from the invitation of that supplier, so a request it
/// was not invited to is not found.
/// </summary>
/// <param name="sessions">The supplier sessions.</param>
/// <param name="records">The requests.</param>
/// <param name="companies">The tenants.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="context">The clock.</param>
public sealed class OwnRfqDesk(
    SupplierPortalSessions sessions,
    SupplierRfqRecords records,
    IRepository<Tenant> companies,
    IRepository<SupplierPortalOnboarding> onboardings,
    SupplierPortalContext context)
{
    private static readonly string[] Visible =
    [
        RfqStatuses.Issued, RfqStatuses.Published, RfqStatuses.BiddingOpen, RfqStatuses.UnderEvaluation, RfqStatuses.Awarded, RfqStatuses.Cancelled, RfqStatuses.Expired,
    ];

    /// <summary>The requests of the supplier, latest deadline first.</summary>
    /// <param name="token">The session token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public async Task<IReadOnlyList<OwnRfqDto>> ListAsync(string? token, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        var supplierId = identity.Supplier.Id;
        var invitations = (await records.Invitations.ListAsync(i => i.SupplierId == supplierId, cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.RfqId)
            .ToDictionary(g => g.Key, g => g.First());
        var ids = invitations.Keys.ToList();
        var rfqs = await records.Rfqs.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var eligible = await MayQuoteAsync(supplierId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rfqs.Where(IsVisible)
                .OrderByDescending(r => r.ResponseDeadline)
                .Select(r => Row(r, invitations[r.Id], eligible)),
        ];
    }

    /// <summary>Opens one request.</summary>
    /// <param name="token">The session token.</param>
    /// <param name="rfqId">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session.</returns>
    /// <exception cref="EntityNotFoundException">The supplier was not invited to the request.</exception>
    public async Task<OwnRfqSession> OpenAsync(string? token, Guid rfqId, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        var supplierId = identity.Supplier.Id;
        var invitations = await records.Invitations.ListAsync(i => i.RfqId == rfqId && i.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        var rfq = invitations.Count == 0 ? null : await records.Rfqs.GetByIdAsync(rfqId, cancellationToken).ConfigureAwait(false);
        var company = identity.Supplier.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        return rfq is null || company is null || !IsVisible(rfq)
            ? throw SupplierPortalErrors.Missing("rfq")
            : new OwnRfqSession(identity, new RfqPortalSession(invitations[0], rfq, company));
    }

    /// <summary>Refuses a rejected or blocked supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="RequestValidationException">The supplier is rejected or blocked.</exception>
    public async Task RequireMayQuoteAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        if (!await MayQuoteAsync(supplierId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("cannot_quote", "supplier", "This supplier cannot submit quotes.");
        }
    }

    /// <summary>The detail of an opened request.</summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detail.</returns>
    public Task<OwnRfqDetailDto> DetailAsync(OwnRfqSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return DetailCoreAsync(session, cancellationToken);
    }

    /// <summary>The own bid.</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bid, or empty.</returns>
    public async Task<OwnRfqQuoteDto?> QuoteAsync(Guid rfqId, Guid supplierId, CancellationToken cancellationToken)
    {
        var bids = await records.Bids.ListAsync(b => b.RfqId == rfqId && b.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        if (bids.Count == 0)
        {
            return null;
        }

        var bid = bids[0];
        var bidId = bid.Id;
        var lines = await records.BidLines.ListAsync(l => l.SupplierQuoteId == bidId, cancellationToken).ConfigureAwait(false);
        return new(
            bid.Id,
            bid.QuoteReference,
            bid.QuoteDate,
            bid.ValidUntil,
            bid.LeadTimeDays,
            ProcurementDecimal.Text(bid.TotalAmount, 2),
            bid.Currency,
            bid.PaymentTermsDays,
            bid.Incoterms,
            bid.Notes,
            bid.QuoteAttachmentFileName,
            bid.Status,
            [
                .. lines.Select(l => new OwnRfqQuoteLineDto(
                    l.RfqLineId,
                    l.IsNoBid,
                    ProcurementDecimal.Text(l.Quantity, 4),
                    ProcurementDecimal.Text(l.UnitPrice, 4),
                    ProcurementDecimal.Text(l.DiscountPercent, 2),
                    ProcurementDecimal.Text(l.TaxRate, 2),
                    ProcurementDecimal.Text(l.LineTotal, 2),
                    l.LeadTimeDays,
                    l.MinimumOrderQuantity is { } minimum ? ProcurementDecimal.Text(minimum, 4) : null,
                    l.SupplierNotes)),
            ]);
    }

    private static bool IsVisible(Rfq rfq) => Visible.Contains(rfq.Status, StringComparer.Ordinal);

    private async Task<OwnRfqDetailDto> DetailCoreAsync(OwnRfqSession session, CancellationToken cancellationToken)
    {
        var rfq = session.Portal.Rfq;
        var rfqId = rfq.Id;
        var eligible = await MayQuoteAsync(session.Identity.Supplier.Id, cancellationToken).ConfigureAwait(false);
        var row = Row(rfq, session.Portal.Invitation, eligible);
        var lines = await records.Lines.ListAsync(l => l.RfqId == rfqId, cancellationToken).ConfigureAwait(false);
        return new(
            row.Id,
            row.RfqNumber,
            row.Title,
            row.Status,
            row.Currency,
            row.ResponseDeadline,
            row.InvitationStatus,
            row.CanQuote,
            rfq.Notes,
            [.. lines.OrderBy(l => l.LineNumber).Select(l => new OwnRfqLineDto(l.Id, l.LineNumber, l.Description, ProcurementDecimal.Text(l.Quantity, 4), l.Uom, l.RequiredByDate))],
            await QuoteAsync(rfqId, session.Identity.Supplier.Id, cancellationToken).ConfigureAwait(false));
    }

    private OwnRfqDto Row(Rfq rfq, RfqInvitation invitation, bool eligible) => new(
        rfq.Id,
        rfq.RfqNumber,
        rfq.Title,
        rfq.Status,
        rfq.Currency,
        rfq.ResponseDeadline,
        invitation.Status,
        eligible && RfqStatuses.IsOpenForBidding(rfq.Status) && context.Now <= rfq.EffectiveDeadline() && InvitationStatuses.CanSubmitBid(invitation.Status));

    private async Task<bool> MayQuoteAsync(Guid supplierId, CancellationToken cancellationToken) =>
        !await onboardings.AnyAsync(
            o => o.SupplierId == supplierId && (o.Status == SupplierPortalVocabulary.Rejected || o.Status == SupplierPortalVocabulary.Blocked),
            cancellationToken).ConfigureAwait(false);
}

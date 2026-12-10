// <copyright file="IssueCpqQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;
using IPasswordHasher = FatturaFacile.Application.Common.Interfaces.IPasswordHasher;

namespace FatturaFacile.Application.Quoting.Issuing;

/// <summary>
/// Handles <see cref="IssueCpqQuoteCommand"/> (Laravel "IssueQuoteRevisionHandler"): a revision without lines is refused (422); a
/// margin below the guardrail of the quote parks it in "pending_approval" unless a manager overrides it; the margin guardrail of
/// the pricing module must allow the document; the earlier open revisions are superseded and the revision is frozen with its
/// snapshot, hash, public link and optional PIN.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="sections">The sections.</param>
/// <param name="lines">The lines.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="documents">The margin documents.</param>
/// <param name="guardrail">The margin guardrail.</param>
/// <param name="hasher">The hasher of the PIN.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The quoting settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueCpqQuoteCommandHandler(
    IRepository<CpqQuote> quotes,
    IRepository<CpqQuoteSection> sections,
    IRepository<CpqQuoteLine> lines,
    QuoteAuditTrail audit,
    MarginDocumentLoader documents,
    MarginGuardrail guardrail,
    IPasswordHasher hasher,
    ICurrentUserService user,
    IDateTimeProvider clock,
    IOptions<QuotingOptions> options,
    IUnitOfWork unitOfWork) : IRequestHandler<IssueCpqQuoteCommand, CpqIssueResultDto>
{
    private const int PinDigits = 6;

    /// <inheritdoc/>
    public Task<CpqIssueResultDto> Handle(IssueCpqQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string NewPin() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString(CultureInfo.InvariantCulture).PadLeft(PinDigits, '0');

    private async Task<CpqIssueResultDto> HandleCoreAsync(IssueCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        quote.AssertEditable();
        var quoteSections = await sections.ListAsync(s => s.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        var quoteLines = await lines.ListAsync(l => l.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        if (quoteLines.Count == 0)
        {
            throw QuotingErrors.WithoutLines();
        }

        var actor = user.UserId?.ToString();
        var snapshot = QuoteSnapshotBuilder.Build(quote, quoteSections, quoteLines);
        var below = quote.MinMarginPercent is { } minimum && snapshot.Totals.MarginPercent is { } margin && margin < minimum;
        if (below && !command.OverrideMarginGuardrail)
        {
            quote.RequestApproval();
            quotes.Update(quote);
            _ = await audit.RecordAsync(quote, "approval_requested", actor, ipAddress: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["margin_percent"] = snapshot.Totals.MarginPercent }, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new CpqIssueResultDto(CpqQuotePresenter.Present(quote), PortalToken: null, PortalUrl: null, Pin: null);
        }

        // A line below the margin policy keeps the proposal from being sent until a manager approved the document.
        var marginDocument = await documents.LoadAsync(MarginDocumentTypes.CpqQuote, quote.Id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.MarginDocument();
        await guardrail.AssertDocumentAllowedAsync(MarginDocumentTypes.CpqQuote, marginDocument, cancellationToken).ConfigureAwait(false);

        return await SendAsync(command, quote, snapshot, below, actor, cancellationToken).ConfigureAwait(false);
    }

    private async Task<CpqIssueResultDto> SendAsync(IssueCpqQuoteCommand command, CpqQuote quote, QuoteSnapshot snapshot, bool overridden, string? actor, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var now = clock.UtcNow;
        var days = command.ValidityDays.Value ?? settings.DefaultValidityDays;
        var validUntil = quote.ValidUntil ?? DateOnly.FromDateTime(now.AddDays(days));
        var token = QuoteSignatureToken.Create();
        var pin = command.UsePin.Value == true ? NewPin() : null;

        // The earlier open revisions of the same quote stop being offered and lose their link.
        var root = quote.RootQuoteId;
        IReadOnlyList<string> openStatuses = [CpqQuoteStatuses.Sent, CpqQuoteStatuses.Viewed, CpqQuoteStatuses.Negotiating];
        var open = await quotes.ListAsync(q => q.RootQuoteId == root && q.Id != quote.Id && openStatuses.Contains(q.Status), cancellationToken).ConfigureAwait(false);
        foreach (var old in open)
        {
            old.Supersede();
            quotes.Update(old);
            _ = await audit.RecordAsync(old, "superseded", actor: null, ipAddress: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["by"] = quote.QuoteNumber }, cancellationToken).ConfigureAwait(false);
        }

        var expiresAt = validUntil.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
        quote.Issue(QuoteJson.Write(snapshot), QuoteJson.Hash(snapshot), validUntil, QuoteSignatureToken.Hash(token), pin is null ? null : hasher.Hash(pin), expiresAt, now);
        quotes.Update(quote);
        _ = await audit.RecordAsync(quote, "sent", actor, ipAddress: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["snapshot_hash"] = quote.SnapshotHash, ["margin_override"] = overridden }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var url = string.Join('/', settings.PortalUrl.TrimEnd('/'), token);
        return new CpqIssueResultDto(CpqQuotePresenter.Present(quote), token, url, pin);
    }
}

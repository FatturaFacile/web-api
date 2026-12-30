// <copyright file="PortalQuoteWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Shared magic-link quote resolution and approval/rejection workflow helpers.
/// </summary>
internal static class PortalQuoteWorkflow
{
    /// <summary>
    /// Resolves the quote targeted by a magic-link token (scoped to a single quote or latest quote for the customer).
    /// </summary>
    /// <param name="accessToken">The resolved portal access token.</param>
    /// <param name="quotes">The quote repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved quote.</returns>
    /// <exception cref="EntityNotFoundException">No matching quote exists for the customer.</exception>
    public static async Task<Quote> ResolveMagicLinkQuoteAsync(
        PortalAccessToken accessToken,
        IRepository<Quote> quotes,
        CancellationToken cancellationToken)
    {
        var scopedId = PortalScopeGuard.GetScopedRecordId(accessToken, "App\\Models\\Quote", nameof(Quote), "quote");

        if (scopedId is { } id)
        {
            var scopedQuote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            return scopedQuote is null || scopedQuote.ContactId != accessToken.ContactId || string.Equals(scopedQuote.Status, QuoteStatus.Draft, StringComparison.Ordinal)
                ? throw PortalErrors.ResourceNotFound("Quote not found.")
                : scopedQuote;
        }

        var candidates = await quotes.ListAsync(
            q => q.ContactId == accessToken.ContactId && q.Status != QuoteStatus.Draft,
            cancellationToken).ConfigureAwait(false);

        return candidates
            .OrderByDescending(q => q.Date)
            .ThenByDescending(q => q.CreatedAt)
            .ThenBy(q => q.Id)
            .FirstOrDefault()
            ?? throw PortalErrors.ResourceNotFound("Quote not found.");
    }

    /// <summary>
    /// Approves and signs a quote on behalf of a portal customer.
    /// </summary>
    /// <param name="token">The portal access token.</param>
    /// <param name="quote">The quote entity.</param>
    /// <param name="approval">The approval inputs and client metadata.</param>
    /// <param name="deps">The workflow dependencies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated portal quote DTO.</returns>
    /// <exception cref="FieldRuleViolationException">The quote is already accepted or cannot be accepted.</exception>
    public static async Task<PortalQuoteDto> ApproveAsync(
        PortalAccessToken token,
        Quote quote,
        ApprovalInput approval,
        WorkflowDependencies deps,
        CancellationToken cancellationToken)
    {
        if (quote.SignedAt is not null || string.Equals(quote.Status, QuoteStatus.Accepted, StringComparison.Ordinal))
        {
            throw PortalErrors.QuoteAlreadyAccepted();
        }

        if (!QuoteStatus.Machine.Allows(quote.Status, QuoteStatus.Accepted))
        {
            throw PortalErrors.QuoteNotAcceptable();
        }

        var now = deps.TimeProvider.GetUtcNow().UtcDateTime;
        var trimmedSigner = approval.SignerName.Trim();
        quote.Sign(trimmedSigner, approval.SignatureData, now);

        if (!string.IsNullOrWhiteSpace(approval.Notes))
        {
            var acceptanceNote = $"Customer Acceptance Note: {approval.Notes.Trim()}";
            var combined = string.IsNullOrWhiteSpace(quote.Notes)
                ? acceptanceNote
                : $"{quote.Notes.Trim()}\n{acceptanceNote}";
            if (combined.Length > Quote.NotesMaxLength)
            {
                combined = combined[..Quote.NotesMaxLength];
            }

            quote.SetTexts(combined, quote.CustomText);
        }

        _ = await deps.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["quote_number"] = quote.QuoteNumber,
            ["signer_name"] = trimmedSigner,
            ["has_signature"] = !string.IsNullOrWhiteSpace(approval.SignatureData),
        };

        _ = await deps.TokenService.LogActivityAsync(
            token,
            "quote_approved",
            subjectType: "quote",
            subjectId: quote.Id,
            client: approval.Client,
            metadata: metadata,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await PortalQuoteMapper.ToDtoAsync(quote, deps.QuoteItems, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Rejects a quote on behalf of a portal customer.
    /// </summary>
    /// <param name="token">The portal access token.</param>
    /// <param name="quote">The quote entity.</param>
    /// <param name="reason">Optional rejection reason.</param>
    /// <param name="client">Client IP/User-Agent metadata.</param>
    /// <param name="deps">The workflow dependencies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated portal quote DTO.</returns>
    /// <exception cref="FieldRuleViolationException">The quote is accepted or cannot be rejected.</exception>
    public static async Task<PortalQuoteDto> RejectAsync(
        PortalAccessToken token,
        Quote quote,
        string? reason,
        PortalClientInfo client,
        WorkflowDependencies deps,
        CancellationToken cancellationToken)
    {
        if (string.Equals(quote.Status, QuoteStatus.Accepted, StringComparison.Ordinal))
        {
            throw PortalErrors.QuoteAcceptedCannotReject();
        }

        // The status machine lets a status move to itself, which would append the reason once more on every replay of the link
        if (string.Equals(quote.Status, QuoteStatus.Rejected, StringComparison.Ordinal) || !QuoteStatus.Machine.Allows(quote.Status, QuoteStatus.Rejected))
        {
            throw PortalErrors.QuoteNotRejectable();
        }

        var trimmedReason = reason?.Trim();
        quote.Reject(trimmedReason);

        _ = await deps.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["quote_number"] = quote.QuoteNumber,
            ["reason"] = trimmedReason,
        };

        _ = await deps.TokenService.LogActivityAsync(
            token,
            "quote_rejected",
            subjectType: "quote",
            subjectId: quote.Id,
            client: client,
            metadata: metadata,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await PortalQuoteMapper.ToDtoAsync(quote, deps.QuoteItems, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Input parameters for quote approval.
    /// </summary>
    /// <param name="SignerName">The signer name.</param>
    /// <param name="SignatureData">Optional signature data.</param>
    /// <param name="Notes">Optional acceptance notes.</param>
    /// <param name="Client">Client metadata.</param>
    internal sealed record ApprovalInput(
        string SignerName,
        string? SignatureData,
        string? Notes,
        PortalClientInfo Client);

    /// <summary>
    /// Shared dependencies for quote approval/rejection workflows.
    /// </summary>
    /// <param name="QuoteItems">The quote item repository.</param>
    /// <param name="TokenService">The portal token service.</param>
    /// <param name="TimeProvider">The time provider.</param>
    /// <param name="UnitOfWork">The unit of work.</param>
    internal sealed record WorkflowDependencies(
        IRepository<QuoteItem> QuoteItems,
        PortalTokenService TokenService,
        TimeProvider TimeProvider,
        IUnitOfWork UnitOfWork);
}

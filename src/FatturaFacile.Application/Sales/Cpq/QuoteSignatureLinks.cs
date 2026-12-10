// <copyright file="QuoteSignatureLinks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The rules shared by the signature routes (Laravel "QuoteSignatureService": "resolve" and "assertCustomerReady"). The public
/// routes carry no session: the token is the credential and the tenant of the quote becomes the active tenant.
/// </summary>
/// <param name="crossTenant">The reader of the links of every tenant.</param>
/// <param name="requests">The signature links of the active tenant.</param>
/// <param name="evaluator">The approval evaluator.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class QuoteSignatureLinks(
    ICrossTenantReader<QuoteSignatureRequest> crossTenant,
    IRepository<QuoteSignatureRequest> requests,
    QuoteApprovalEvaluator evaluator,
    ITenantProvider tenants,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The validity of a link created without one, in hours.
    /// </summary>
    public const int DefaultValidityHours = 168;

    /// <summary>
    /// The field the errors of a link are reported on.
    /// </summary>
    public const string TokenField = "token";

    private const string QuoteField = "quote";

    /// <summary>
    /// Finds the open link of a token and makes its tenant the active tenant.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link, tracked in the active tenant.</returns>
    /// <exception cref="RequestValidationException">The link is unknown, revoked, already used or expired.</exception>
    public Task<QuoteSignatureRequest> ResolveAsync(string? token, CancellationToken cancellationToken) => ResolveCoreAsync(token, cancellationToken);

    /// <summary>
    /// Checks that a quote can go to the customer: it is draft, approved or sent and needs no approval it does not have.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the quote is ready.</returns>
    /// <exception cref="RequestValidationException">The quote cannot be signed or still needs an approval.</exception>
    public Task AssertCustomerReadyAsync(Quote quote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return AssertCustomerReadyCoreAsync(quote, cancellationToken);
    }

    private async Task<QuoteSignatureRequest> ResolveCoreAsync(string? token, CancellationToken cancellationToken)
    {
        var hash = QuoteSignatureToken.Hash(token ?? string.Empty);
        var found = (await crossTenant.ListAsync(r => r.TokenHash == hash, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RequestValidationException.ForField(TokenField, "This signature link is not valid.");
        if (found.RevokedAt is not null || string.Equals(found.Status, QuoteSignatureStatuses.Revoked, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(TokenField, "This signature link has been revoked.");
        }

        if (!found.IsPending)
        {
            throw RequestValidationException.ForField(TokenField, "This signature link has already been used.");
        }

        if (found.ExpiresAt <= clock.UtcNow)
        {
            throw RequestValidationException.ForField(TokenField, "This signature link has expired.");
        }

        tenants.SetTenant(found.TenantId);
        return await requests.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField(TokenField, "This signature link is not valid.");
    }

    private async Task AssertCustomerReadyCoreAsync(Quote quote, CancellationToken cancellationToken)
    {
        var status = quote.Status;
        if (status is not (QuoteStatus.Draft or QuoteStatus.Approved or QuoteStatus.Sent))
        {
            throw RequestValidationException.ForField(QuoteField, "This quote can no longer be signed.");
        }

        if (!await evaluator.IsClearedAsync(quote, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(QuoteField, "The quote needs an internal approval before it can go to the customer.");
        }
    }
}

// <copyright file="PublicQuoteGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;
using IPasswordHasher = FatturaFacile.Application.Common.Interfaces.IPasswordHasher;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The door of the customer portal (Laravel "PublicQuoteGate"): the token of the public link is the credential and the company
/// of the quote comes from it. An unknown, closed, superseded or expired link never says why; a proposal protected by a PIN
/// needs the session the PIN opened.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="quotes">The quotes of the company.</param>
/// <param name="tenants">The company of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="hasher">The hasher of the PIN.</param>
/// <param name="sessions">The portal sessions.</param>
/// <param name="options">The quoting settings.</param>
public sealed class PublicQuoteGate(
    ICrossTenantReader<CpqQuote> crossTenant,
    IRepository<CpqQuote> quotes,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IPasswordHasher hasher,
    IProposalSessionStore sessions,
    IOptions<QuotingOptions> options)
{
    /// <summary>
    /// Opens the quote behind a link and sets the company of the request.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN, if any.</param>
    /// <param name="allowClosed">Whether an accepted or converted quote can still be opened, to download its documents.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    public Task<CpqQuote> ResolveAsync(string? token, string? session, bool allowClosed, CancellationToken cancellationToken) =>
        ResolveCoreAsync(token, session, allowClosed, cancellationToken);

    /// <summary>
    /// Exchanges the PIN of a proposal for a session.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="pin">The PIN.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session token.</returns>
    public Task<string> VerifyPinAsync(string? token, string pin, CancellationToken cancellationToken) =>
        VerifyPinCoreAsync(token, pin, cancellationToken);

    private bool IsReachable(CpqQuote? quote, bool allowClosed)
    {
        if (quote?.PublicExpiresAt is not { } expiresAt)
        {
            return false;
        }

        // The expiry binds every open proposal; only the documents of an already signed quote stay downloadable afterwards.
        return CpqQuoteStatuses.IsOpenForCustomer(quote.Status)
            ? expiresAt > clock.UtcNow
            : allowClosed && (string.Equals(quote.Status, CpqQuoteStatuses.Accepted, StringComparison.Ordinal) || string.Equals(quote.Status, CpqQuoteStatuses.Converted, StringComparison.Ordinal));
    }

    private bool CanExchangePin(CpqQuote? quote) =>
        quote is { PublicPinHash: not null } && CpqQuoteStatuses.IsOpenForCustomer(quote.Status) && IsReachable(quote, allowClosed: false);

    private async Task<CpqQuote?> FindAsync(string? token, CancellationToken cancellationToken)
    {
        var hash = QuoteSignatureToken.Hash(token ?? string.Empty);
        var found = await crossTenant.ListAsync(q => q.PublicTokenHash == hash, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0];
    }

    private async Task<CpqQuote> ResolveCoreAsync(string? token, string? session, bool allowClosed, CancellationToken cancellationToken)
    {
        var found = await FindAsync(token, cancellationToken).ConfigureAwait(false);
        if (found is null || !IsReachable(found, allowClosed))
        {
            throw QuotingErrors.InvalidLink();
        }

        tenants.SetTenant(found.TenantId);
        var admitted = found.PublicPinHash is null || await sessions.IsSessionValidAsync(found.Id, session, cancellationToken).ConfigureAwait(false);
        return admitted
            ? await quotes.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.InvalidLink()
            : throw QuotingErrors.PinRequired();
    }

    private async Task<string> VerifyPinCoreAsync(string? token, string pin, CancellationToken cancellationToken)
    {
        var found = await FindAsync(token, cancellationToken).ConfigureAwait(false);
        if (found is null || !CanExchangePin(found))
        {
            throw QuotingErrors.InvalidLink();
        }

        var settings = options.Value;
        var window = TimeSpan.FromMinutes(settings.PinLockoutMinutes);
        if (await sessions.CountFailuresAsync(found.Id, cancellationToken).ConfigureAwait(false) >= settings.PinMaxAttempts)
        {
            throw QuotingErrors.Locked((int)window.TotalSeconds);
        }

        if (!hasher.Verify(pin, found.PublicPinHash!))
        {
            await sessions.RegisterFailureAsync(found.Id, window, cancellationToken).ConfigureAwait(false);
            throw QuotingErrors.WrongPin();
        }

        await sessions.ClearFailuresAsync(found.Id, cancellationToken).ConfigureAwait(false);
        return await sessions.OpenSessionAsync(found.Id, TimeSpan.FromMinutes(settings.PinSessionTtlMinutes), cancellationToken).ConfigureAwait(false);
    }
}

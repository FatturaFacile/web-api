// <copyright file="SigningGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// The door of the public signing portal (Laravel "SigningService::resolveToken"): the secret token of the link is the credential and
/// identifies the recipient, the envelope and the company, which becomes the company of the request. Only the SHA-256 of a token is
/// stored and looked up; every failure is the same 404. A link that is past its expiry closes the envelope.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="recipients">The recipients of the company.</param>
/// <param name="envelopes">The envelopes of the company.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The company of the request.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SigningGate(
    ICrossTenantReader<SignatureRecipient> crossTenant,
    IRepository<SignatureRecipient> recipients,
    IRepository<SignatureEnvelope> envelopes,
    IRepository<Tenant> companies,
    ITenantProvider tenants,
    SigningEngine engine,
    IUnitOfWork unitOfWork)
{
    /// <summary>Opens the signing link and sets the company of the request.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The envelope and the recipient the link belongs to.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The link is not valid.</exception>
    public Task<SigningLink> ResolveAsync(string? token, CancellationToken cancellationToken) => ResolveCoreAsync(token, cancellationToken);

    private async Task<SigningLink> ResolveCoreAsync(string? token, CancellationToken cancellationToken)
    {
        var trimmed = token?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw SignatureErrors.LinkInvalid();
        }

        var hash = SignatureTokens.Hash(trimmed);
        var found = await crossTenant.ListAsync(r => r.AccessTokenHash == hash, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is not { } tenantId)
        {
            throw SignatureErrors.LinkInvalid();
        }

        _ = await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.LinkInvalid();
        tenants.SetTenant(tenantId);
        var recipient = await recipients.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.LinkInvalid();
        var envelope = await envelopes.GetByIdAsync(recipient.EnvelopeId, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.LinkInvalid();
        if (recipient.TokenExpiresAt is { } expires && expires <= engine.UtcNow && !SignatureEnvelopeStatuses.IsFinal(envelope.Status)
            && await engine.ExpireIfDueAsync(envelope, cancellationToken).ConfigureAwait(false))
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new SigningLink(envelope, recipient);
    }
}

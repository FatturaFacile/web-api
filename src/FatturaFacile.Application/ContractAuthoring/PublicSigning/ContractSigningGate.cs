// <copyright file="ContractSigningGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// The door of the public signing page (Laravel "PublicSigningService::resolve"): the secret token of the link is the credential and
/// identifies the signer, the request and the company, which becomes the company of the request. Only the SHA-256 of a token is
/// stored and looked up; every failure is the same 404.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="signers">The signers of the company.</param>
/// <param name="requests">The signature requests of the company.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The company of the request.</param>
public sealed class ContractSigningGate(
    ICrossTenantReader<ContractSigner> crossTenant,
    IRepository<ContractSigner> signers,
    IRepository<ContractSignatureRequest> requests,
    IRepository<Tenant> companies,
    ITenantProvider tenants)
{
    /// <summary>Opens the signing link and sets the company of the request.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request, the signer and the company the link belongs to.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The link is not valid.</exception>
    public Task<ContractSigningLink> ResolveAsync(string? token, CancellationToken cancellationToken) =>
        ResolveCoreAsync(token, cancellationToken);

    private async Task<ContractSigningLink> ResolveCoreAsync(string? token, CancellationToken cancellationToken)
    {
        var trimmed = token?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw ContractAuthoringErrors.SigningLinkInvalid();
        }

        var hash = ContractSigningTokens.Hash(trimmed);
        var found = await crossTenant.ListAsync(s => s.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is not { } tenantId)
        {
            throw ContractAuthoringErrors.SigningLinkInvalid();
        }

        var company = await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.SigningLinkInvalid();
        tenants.SetTenant(tenantId);
        var signer = await signers.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.SigningLinkInvalid();
        var request = await requests.GetByIdAsync(signer.RequestId, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.SigningLinkInvalid();
        return new ContractSigningLink(request, signer, trimmed, company.Name);
    }
}

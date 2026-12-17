// <copyright file="GatewayAuthenticator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>Authenticates an edge gateway by the HMAC-SHA256 of the raw body and enters its company.</summary>
/// <param name="crossTenant">The gateways of every company.</param>
/// <param name="gateways">The gateways of the active company.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="tenants">The active company.</param>
public sealed class GatewayAuthenticator(
    ICrossTenantReader<ManufacturingEdgeGateway> crossTenant,
    IRepository<ManufacturingEdgeGateway> gateways,
    ISecretProtector protector,
    ITenantProvider tenants)
{
    /// <summary>Signs a body with a secret.</summary>
    /// <param name="secret">The secret.</param>
    /// <param name="body">The raw body.</param>
    /// <returns>The lowercase hexadecimal signature.</returns>
    public static string Sign(string secret, string body)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(body);
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body)));
    }

    /// <summary>Authenticates a gateway.</summary>
    /// <param name="gatewayId">The value of the gateway header.</param>
    /// <param name="signature">The value of the signature header.</param>
    /// <param name="body">The raw body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The gateway, tracked, with its company active.</returns>
    /// <exception cref="UnauthenticatedException">The gateway or the signature is not valid.</exception>
    public async Task<ManufacturingEdgeGateway> AuthenticateAsync(string? gatewayId, string? signature, string body, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(gatewayId, out var id) || string.IsNullOrEmpty(signature))
        {
            throw EdgeErrors.InvalidSignature();
        }

        var known = (await crossTenant.ListAsync(g => g.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (known is not { IsActive: true, TenantId: { } tenantId }
            || !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(Sign(protector.Unprotect(known.SecretProtected), body)),
                Encoding.UTF8.GetBytes(signature.ToLowerInvariant())))
        {
            throw EdgeErrors.InvalidSignature();
        }

        tenants.SetTenant(tenantId);
        return await gateways.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EdgeErrors.InvalidSignature();
    }
}

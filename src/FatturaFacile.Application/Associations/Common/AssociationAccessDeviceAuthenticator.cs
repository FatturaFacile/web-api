// <copyright file="AssociationAccessDeviceAuthenticator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Authenticates QR/badge reader devices via X-Device-Key and X-Device-Secret headers and binds the tenant context.
/// </summary>
/// <param name="crossTenantDevices">Cross-tenant reader for access devices.</param>
/// <param name="devices">Tenant-scoped device repository.</param>
/// <param name="tenants">Tenant repository.</param>
/// <param name="tenantProvider">Active tenant provider.</param>
public sealed class AssociationAccessDeviceAuthenticator(
    ICrossTenantReader<AssociationAccessDevice> crossTenantDevices,
    IRepository<AssociationAccessDevice> devices,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    /// <summary>
    /// Computes the lowercase SHA-256 hex digest of a device secret.
    /// </summary>
    /// <param name="secret">The plaintext secret.</param>
    /// <returns>The lowercase SHA-256 hex digest.</returns>
    public static string HashSecret(string secret) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

    /// <summary>
    /// Authenticates a reader device, binds its tenant, and enforces maintenance mode on writes.
    /// </summary>
    /// <param name="deviceKey">The X-Device-Key header value.</param>
    /// <param name="deviceSecret">The X-Device-Secret header value.</param>
    /// <param name="isUnsafeMethod">Whether the request is an unsafe write method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked <see cref="AssociationAccessDevice"/>.</returns>
    public Task<AssociationAccessDevice> AuthenticateAsync(
        string? deviceKey,
        string? deviceSecret,
        bool isUnsafeMethod = true,
        CancellationToken cancellationToken = default) =>
        AuthenticateCoreAsync(deviceKey, deviceSecret, isUnsafeMethod, cancellationToken);

    private static bool VerifySecret(string expectedHash, string secret)
    {
        var actualHash = HashSecret(secret);
        var left = Encoding.UTF8.GetBytes(expectedHash);
        var right = Encoding.UTF8.GetBytes(actualHash);
        return left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }

    private async Task<AssociationAccessDevice> AuthenticateCoreAsync(
        string? deviceKey,
        string? deviceSecret,
        bool isUnsafeMethod,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(deviceKey) || string.IsNullOrWhiteSpace(deviceSecret))
        {
            throw AssociationErrors.DeviceUnauthorized();
        }

        var found = await crossTenantDevices.ListAsync(
            d => d.DeviceKey == deviceKey && d.IsActive,
            cancellationToken).ConfigureAwait(false);
        var candidate = found.Count > 0 ? found[0] : null;

        if (candidate?.TenantId is not { } tenantId || !VerifySecret(candidate.SecretHash, deviceSecret))
        {
            throw AssociationErrors.DeviceUnauthorized();
        }

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (tenant is null || tenant.Status != TenantStatus.Active)
        {
            throw AssociationErrors.DeviceUnauthorized();
        }

        if (isUnsafeMethod && tenant.IsMaintenance)
        {
            throw AssociationErrors.MaintenanceMode();
        }

        tenantProvider.SetTenant(tenantId);

        return await devices.GetByIdAsync(candidate.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.DeviceUnauthorized();
    }
}

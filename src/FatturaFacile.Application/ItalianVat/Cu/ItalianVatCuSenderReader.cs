// <copyright file="ItalianVatCuSenderReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Reads the sender data of the active tenant: identifiers from the tenant, contacts from its settings.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class ItalianVatCuSenderReader(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string Italy = "IT";

    /// <summary>Builds the sender of a tenant.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The sender.</returns>
    public static ItalianVatCuSender From(Tenant? tenant)
    {
        var fiscal = string.IsNullOrEmpty(tenant?.FiscalCode) ? tenant?.VatNumber : tenant.FiscalCode;
        var taxCode = (fiscal ?? string.Empty).Trim().ToUpperInvariant();
        if (taxCode.StartsWith(Italy, StringComparison.Ordinal) && taxCode.Length == 13 && taxCode[2..].All(char.IsAsciiDigit))
        {
            taxCode = taxCode[2..];
        }

        var email = Setting(tenant, "email");
        return new ItalianVatCuSender(
            taxCode,
            (tenant?.VatNumber ?? string.Empty).Trim(),
            (string.IsNullOrEmpty(tenant?.LegalName) ? tenant?.Name : tenant.LegalName) ?? string.Empty,
            Setting(tenant, "street"),
            Setting(tenant, "postal_code"),
            Setting(tenant, "city"),
            Setting(tenant, "province").ToUpperInvariant(),
            Setting(tenant, "phone"),
            email.Length > 0 ? email : (tenant?.PecEmail ?? string.Empty).Trim());
    }

    /// <summary>Reads the sender of the active tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sender.</returns>
    public async Task<ItalianVatCuSender> ReadAsync(CancellationToken cancellationToken) =>
        From(await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false));

    private static string Setting(Tenant? tenant, string key) =>
        tenant?.Settings is { } settings && settings.TryGetValue(key, out var value) && value.ValueKind is JsonValueKind.String or JsonValueKind.Number
            ? value.ToString().Trim()
            : string.Empty;
}

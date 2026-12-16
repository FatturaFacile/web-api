// <copyright file="DunningCreditor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Describes the company as the creditor of an enforcement request: its legal name, UID and the address of its "company" preferences.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class DunningCreditor(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string CompanyGroup = "company";

    /// <summary>Reads the creditor.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The creditor; with empty fields when no company is active.</returns>
    public async Task<DossierParty> ReadAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (tenant is null)
        {
            return new DossierParty(string.Empty, Uid: null, string.Empty, string.Empty, string.Empty, Canton: null, Country: null);
        }

        var company = tenant.Preferences().TryGetValue(CompanyGroup, out var values) && values.ValueKind == JsonValueKind.Object ? values : (JsonElement?)null;
        string? Option(string key) => company is { } element && element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        var street = (Option("street") ?? Option("address_line_1") ?? string.Empty) + " " + (Option("house_number") ?? string.Empty);
        var name = string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName;
        return new DossierParty(name, tenant.UidNumber, street.Trim(), Option("postal_code") ?? string.Empty, Option("city") ?? Option("address_line_2") ?? string.Empty, Canton: null, tenant.Country);
    }
}

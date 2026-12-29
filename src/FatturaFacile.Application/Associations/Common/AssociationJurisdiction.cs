// <copyright file="AssociationJurisdiction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// The settings and the jurisdiction of the association: the one set in the settings, otherwise the country of the company.
/// </summary>
/// <param name="settings">The settings.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The tenant in use.</param>
public sealed class AssociationJurisdiction(IRepository<AssociationSetting> settings, IRepository<Tenant> companies, ITenantProvider tenants)
{
    /// <summary>The Swiss jurisdiction.</summary>
    public const string Switzerland = "CH";

    /// <summary>The Italian jurisdiction.</summary>
    public const string Italy = "IT";

    /// <summary>Gets the settings of the company, or the defaults when none are saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<AssociationSetting> SettingsAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : new AssociationSetting();
    }

    /// <summary>Gets the company in use.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No company is in use.</exception>
    public async Task<Tenant> CompanyAsync(CancellationToken cancellationToken) =>
        (tenants.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null)
            ?? throw AssociationErrors.NotFound("Company not found.");

    /// <summary>Gets the jurisdiction of the association.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Either <see cref="Switzerland"/> or <see cref="Italy"/>.</returns>
    public async Task<string> CurrentAsync(CancellationToken cancellationToken)
    {
        var configured = (await SettingsAsync(cancellationToken).ConfigureAwait(false)).Jurisdiction;
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured.ToUpperInvariant();
        }

        var company = await CompanyAsync(cancellationToken).ConfigureAwait(false);
        return string.Equals(company.Country, Switzerland, StringComparison.OrdinalIgnoreCase) ? Switzerland : Italy;
    }
}

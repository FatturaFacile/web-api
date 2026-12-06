// <copyright file="UnrealisedGainPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// Resolves the treatment of an unrealised exchange gain (Laravel "OpenItemFxRevaluationService::resolveUnrealisedGainTreatment",
/// CO Art. 960a imparity): provision, suppress or recognise.
/// </summary>
/// <param name="settings">The ledger settings repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class UnrealisedGainPolicy(IRepository<LedgerSetting> settings, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string SwissCountry = "CH";

    /// <summary>
    /// Resolves the treatment: recognise when the tenant does not enforce the imparity principle, else the treatment of the ledger
    /// settings, else provision for a Swiss tenant and recognise for any other.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One of <see cref="UnrealisedGainTreatments"/>.</returns>
    public async Task<string> ResolveAsync(CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (setting is { EnforceSwissImparityPrinciple: false })
        {
            return UnrealisedGainTreatments.Recognise;
        }

        if (setting?.UnrealisedGainTreatment is { } stored && UnrealisedGainTreatments.IsValid(stored))
        {
            return stored;
        }

        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var country = string.IsNullOrEmpty(tenant?.Country) ? "IT" : tenant.Country.ToUpperInvariant();
        return string.Equals(country, SwissCountry, StringComparison.Ordinal) ? UnrealisedGainTreatments.Provision : UnrealisedGainTreatments.Recognise;
    }
}

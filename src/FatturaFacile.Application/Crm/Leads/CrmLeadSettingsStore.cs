// <copyright file="CrmLeadSettingsStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>The lead settings of the active company.</summary>
/// <param name="settings">The settings.</param>
public sealed class CrmLeadSettingsStore(IRepository<CrmLeadSetting> settings)
{
    /// <summary>Rates a score.</summary>
    /// <param name="setting">The settings.</param>
    /// <param name="score">The score.</param>
    /// <returns>The rating.</returns>
    public static string Rating(CrmLeadSetting setting, int score)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return score switch
        {
            _ when score >= setting.HotThreshold => CrmLeadRatings.Hot,
            _ when score >= setting.WarmThreshold => CrmLeadRatings.Warm,
            _ => CrmLeadRatings.Cold,
        };
    }

    /// <summary>Gets the saved settings, or the defaults (not added to the store).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<CrmLeadSetting> GetAsync(CancellationToken cancellationToken) =>
        (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new CrmLeadSetting();
}

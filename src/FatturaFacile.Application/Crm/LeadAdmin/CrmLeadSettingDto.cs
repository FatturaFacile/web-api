// <copyright file="CrmLeadSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>The lead settings.</summary>
/// <param name="WarmThreshold">The score from which a lead is warm.</param>
/// <param name="HotThreshold">The score from which a lead is hot.</param>
/// <param name="AutoQualifyThreshold">The score from which a new lead is qualified.</param>
/// <param name="DedupMode">"auto_merge" or "notify".</param>
/// <param name="DedupLevenshteinMax">The most edits between similar company names.</param>
/// <param name="DedupSimilarityMin">The lowest similarity of company names.</param>
/// <param name="DefaultCountry">The country of leads without one.</param>
public sealed record CrmLeadSettingDto(
    int WarmThreshold,
    int HotThreshold,
    int AutoQualifyThreshold,
    string DedupMode,
    int DedupLevenshteinMax,
    decimal DedupSimilarityMin,
    string DefaultCountry)
{
    /// <summary>Builds the answer of the settings.</summary>
    /// <param name="setting">The settings.</param>
    /// <returns>The answer.</returns>
    public static CrmLeadSettingDto From(CrmLeadSetting setting)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return new CrmLeadSettingDto(
            setting.WarmThreshold,
            setting.HotThreshold,
            setting.AutoQualifyThreshold,
            setting.DedupMode,
            setting.DedupLevenshteinMax,
            setting.DedupSimilarityMin,
            setting.DefaultCountry);
    }
}

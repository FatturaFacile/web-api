// <copyright file="SaveCrmLeadSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Changes the lead settings; a missing value keeps the current one.</summary>
public sealed record SaveCrmLeadSettingsCommand : ICommand<CrmLeadSettingDto>
{
    /// <summary>Gets the score from which a lead is warm.</summary>
    public int? WarmThreshold { get; init; }

    /// <summary>Gets the score from which a lead is hot.</summary>
    public int? HotThreshold { get; init; }

    /// <summary>Gets the score from which a new lead is qualified.</summary>
    public int? AutoQualifyThreshold { get; init; }

    /// <summary>Gets the treatment of duplicates.</summary>
    public string? DedupMode { get; init; }

    /// <summary>Gets the most edits between similar company names.</summary>
    public int? DedupLevenshteinMax { get; init; }

    /// <summary>Gets the lowest similarity of company names.</summary>
    public decimal? DedupSimilarityMin { get; init; }

    /// <summary>Gets the country of leads without one.</summary>
    public string? DefaultCountry { get; init; }
}

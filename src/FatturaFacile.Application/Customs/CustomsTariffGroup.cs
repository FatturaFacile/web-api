// <copyright file="CustomsTariffGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>The lines used before with the same code, key, origin, description and packaging.</summary>
public sealed class CustomsTariffGroup
{
    /// <summary>Gets the tariff number.</summary>
    public string CommodityCode { get; init; } = string.Empty;

    /// <summary>Gets the statistical key.</summary>
    public int? StatisticalCode { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public string? OriginCountry { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the packaging type.</summary>
    public string? PackagingType { get; init; }

    /// <summary>Gets how often the line was used.</summary>
    public int TimesUsed { get; init; }

    /// <summary>Gets when a declaration with the line was last created.</summary>
    public DateTime? LastUsedAt { get; init; }
}

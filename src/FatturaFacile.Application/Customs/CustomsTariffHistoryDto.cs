// <copyright file="CustomsTariffHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>A tariff line of the history.</summary>
public sealed class CustomsTariffHistoryDto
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

    /// <summary>Gets or sets the newest line of the group, to reuse it.</summary>
    public Guid LastItemId { get; set; }

    /// <summary>Gets how often the line was used.</summary>
    public int TimesUsed { get; init; }

    /// <summary>Gets when the line was last used.</summary>
    public DateTime? LastUsedAt { get; init; }
}

// <copyright file="BeekeepingParametersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The statutory parameters of the module.
/// </summary>
public sealed record BeekeepingParametersDto
{
    /// <summary>Gets or initializes the foraging radius.</summary>
    public int ForagingRadiusM { get; init; }

    /// <summary>Gets or initializes the moisture warning.</summary>
    public decimal MoistureWarning { get; init; }

    /// <summary>Gets or initializes the moisture limit.</summary>
    public decimal MoistureLimit { get; init; }

    /// <summary>Gets or initializes the HMF warning.</summary>
    public decimal HmfWarning { get; init; }

    /// <summary>Gets or initializes the HMF limit.</summary>
    public decimal HmfLimit { get; init; }

    /// <summary>Gets or initializes the best-before months.</summary>
    public int BestBeforeMonths { get; init; }

    /// <summary>Gets or initializes the census windows by country.</summary>
    public IReadOnlyDictionary<string, BeekeepingCensusWindowDto> Census { get; init; } = new Dictionary<string, BeekeepingCensusWindowDto>(StringComparer.Ordinal);

    /// <summary>Gets or initializes the Swiss reduced rate.</summary>
    public decimal ChReducedRate { get; init; }

    /// <summary>Gets or initializes the Swiss standard rate.</summary>
    public decimal ChStandardRate { get; init; }
}

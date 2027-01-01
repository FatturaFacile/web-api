// <copyright file="CrmForecastFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>The figures of a period, of the whole team or of a representative.</summary>
public class CrmForecastFiguresDto
{
    /// <summary>Gets or sets the key of the period.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the label of the period.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly Start { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly End { get; set; }

    /// <summary>Gets or sets the open pipeline.</summary>
    public string Pipeline { get; set; } = "0.00";

    /// <summary>Gets or sets the open best case.</summary>
    public string BestCase { get; set; } = "0.00";

    /// <summary>Gets or sets the open commit.</summary>
    public string Commit { get; set; } = "0.00";

    /// <summary>Gets or sets the won amount.</summary>
    public string ClosedWon { get; set; } = "0.00";

    /// <summary>Gets or sets the lost amount.</summary>
    public string ClosedLost { get; set; } = "0.00";

    /// <summary>Gets or sets the open amount weighted by probability.</summary>
    public string WeightedOpen { get; set; } = "0.00";

    /// <summary>Gets or sets the open deals.</summary>
    public int OpenCount { get; set; }

    /// <summary>Gets or sets the won deals.</summary>
    public int WonCount { get; set; }

    /// <summary>Gets or sets the lost deals.</summary>
    public int LostCount { get; set; }

    /// <summary>Gets or sets the quota.</summary>
    public string Quota { get; set; } = "0.00";

    /// <summary>Gets or sets won plus commit.</summary>
    public string CommitForecast { get; set; } = "0.00";

    /// <summary>Gets or sets won plus commit plus best case.</summary>
    public string BestCaseForecast { get; set; } = "0.00";

    /// <summary>Gets or sets won plus weighted open.</summary>
    public string WeightedForecast { get; set; } = "0.00";
}

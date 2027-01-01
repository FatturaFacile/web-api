// <copyright file="CrmForecastTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Figures with their attainment of the quota.</summary>
public class CrmForecastTotalsDto : CrmForecastFiguresDto
{
    /// <summary>Gets or sets won over quota in percent.</summary>
    public string AttainmentPercent { get; set; } = "0.00";

    /// <summary>Gets or sets the commit forecast over quota.</summary>
    public string CommitAttainmentPercent { get; set; } = "0.00";

    /// <summary>Gets or sets the best case forecast over quota.</summary>
    public string BestCaseAttainmentPercent { get; set; } = "0.00";

    /// <summary>Gets or sets the weighted forecast over quota.</summary>
    public string WeightedAttainmentPercent { get; set; } = "0.00";

    /// <summary>Gets or sets the quota not yet won.</summary>
    public string GapToQuota { get; set; } = "0.00";
}

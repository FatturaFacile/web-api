// <copyright file="CrmForecastRepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>The figures of a representative.</summary>
public sealed class CrmForecastRepDto : CrmForecastTotalsDto
{
    /// <summary>Gets or sets the representative.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string? Name { get; set; }
}

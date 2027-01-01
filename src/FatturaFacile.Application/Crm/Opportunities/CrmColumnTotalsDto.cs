// <copyright file="CrmColumnTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>The totals of a board column or of the whole board.</summary>
public sealed class CrmColumnTotalsDto
{
    /// <summary>Gets or sets the count.</summary>
    public int Count { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public string Amount { get; set; } = string.Empty;

    /// <summary>Gets or sets the weighted amount.</summary>
    public string WeightedAmount { get; set; } = string.Empty;
}

// <copyright file="CrmLossBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Lost deals grouped by reason or competitor.</summary>
public sealed class CrmLossBucketDto
{
    /// <summary>Gets or sets the code.</summary>
    public string? Code { get; set; }

    /// <summary>Gets or sets the label.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets the competitor.</summary>
    public string? Competitor { get; set; }

    /// <summary>Gets or sets the count.</summary>
    public int Count { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public string Amount { get; set; } = string.Empty;
}

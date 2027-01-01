// <copyright file="CrmScoreExplanationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>The stored score of a lead next to what the rules give now.</summary>
public sealed class CrmScoreExplanationDto
{
    /// <summary>Gets or sets the lead.</summary>
    public Guid LeadId { get; set; }

    /// <summary>Gets or sets the stored score.</summary>
    public int Score { get; set; }

    /// <summary>Gets or sets the stored rating.</summary>
    public string Rating { get; set; } = string.Empty;

    /// <summary>Gets or sets the stored model.</summary>
    public string? Model { get; set; }

    /// <summary>Gets or sets the stored contributions.</summary>
    public IReadOnlyList<object> Breakdown { get; set; } = [];

    /// <summary>Gets or sets when the score was computed.</summary>
    public DateTime? CalculatedAt { get; set; }

    /// <summary>Gets or sets what the rules give now.</summary>
    public CrmScoreResult Current { get; set; } = new();
}

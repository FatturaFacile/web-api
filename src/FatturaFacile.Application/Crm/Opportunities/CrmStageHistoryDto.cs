// <copyright file="CrmStageHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>A stage change of a deal.</summary>
public sealed class CrmStageHistoryDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the from stage.</summary>
    public string? FromStage { get; set; }

    /// <summary>Gets or sets the to stage.</summary>
    public string ToStage { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the probability.</summary>
    public decimal Probability { get; set; }

    /// <summary>Gets or sets the weighted amount.</summary>
    public decimal WeightedAmount { get; set; }

    /// <summary>Gets or sets the loss reason code.</summary>
    public string? LossReasonCode { get; set; }

    /// <summary>Gets or sets the winning competitor.</summary>
    public string? WinningCompetitor { get; set; }

    /// <summary>Gets or sets the changed by user id.</summary>
    public Guid? ChangedByUserId { get; set; }

    /// <summary>Gets or sets the created at.</summary>
    public DateTime? CreatedAt { get; set; }
}

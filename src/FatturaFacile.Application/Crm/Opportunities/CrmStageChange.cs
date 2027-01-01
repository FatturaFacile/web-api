// <copyright file="CrmStageChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>What a stage change asks for.</summary>
public sealed class CrmStageChange
{
    /// <summary>Gets the new amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the probability.</summary>
    public decimal? Probability { get; init; }

    /// <summary>Gets the forecast category.</summary>
    public string? ForecastCategory { get; init; }

    /// <summary>Gets the free reason of the win or loss.</summary>
    public string? WinLossReason { get; init; }

    /// <summary>Gets the code of the loss reason.</summary>
    public string? LossReasonCode { get; init; }

    /// <summary>Gets the notes about the loss.</summary>
    public string? LossNotes { get; init; }

    /// <summary>Gets the winning competitor.</summary>
    public string? Competitor { get; init; }

    /// <summary>Gets the close date.</summary>
    public DateOnly? ActualCloseDate { get; init; }

    /// <summary>Gets the position on the board column; the end when empty.</summary>
    public int? Position { get; init; }
}

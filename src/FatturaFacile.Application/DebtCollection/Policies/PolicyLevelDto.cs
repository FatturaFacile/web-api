// <copyright file="PolicyLevelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>A level of a dunning policy.</summary>
public sealed record PolicyLevelDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the level, 0 to 3.</summary>
    public int Level { get; init; }

    /// <summary>Gets the days overdue from which the level applies.</summary>
    public int MinDaysOverdue { get; init; }

    /// <summary>Gets the days to wait after the previous notice.</summary>
    public int WaitDays { get; init; }

    /// <summary>Gets the days granted to pay.</summary>
    public int DeadlineDays { get; init; }

    /// <summary>Gets the dunning fee.</summary>
    public decimal FeeAmount { get; init; }

    /// <summary>Gets a value indicating whether interest is charged at this level.</summary>
    public bool ChargeInterest { get; init; }

    /// <summary>Gets the channels.</summary>
    public IReadOnlyList<string> Channels { get; init; } = [];

    /// <summary>Gets a value indicating whether the notice warns of legal action.</summary>
    public bool LegalWarning { get; init; }

    /// <summary>Gets a value indicating whether the level is used.</summary>
    public bool IsActive { get; init; }
}

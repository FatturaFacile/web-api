// <copyright file="PolicyLevelInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>The fields sent for one level of a policy.</summary>
public sealed record PolicyLevelInput
{
    /// <summary>Gets the level, 0 to 3.</summary>
    public Optional<int?> Level { get; init; }

    /// <summary>Gets the days overdue from which the level applies.</summary>
    public Optional<int?> MinDaysOverdue { get; init; }

    /// <summary>Gets the days to wait after the previous notice.</summary>
    public Optional<int?> WaitDays { get; init; }

    /// <summary>Gets the days granted to pay.</summary>
    public Optional<int?> DeadlineDays { get; init; }

    /// <summary>Gets the dunning fee.</summary>
    public Optional<decimal?> FeeAmount { get; init; }

    /// <summary>Gets a value indicating whether interest is charged.</summary>
    public Optional<bool?> ChargeInterest { get; init; }

    /// <summary>Gets the channels.</summary>
    public Optional<IReadOnlyList<string>?> Channels { get; init; }

    /// <summary>Gets a value indicating whether the notice warns of legal action.</summary>
    public Optional<bool?> LegalWarning { get; init; }

    /// <summary>Gets a value indicating whether the level is used.</summary>
    public Optional<bool?> IsActive { get; init; }
}

// <copyright file="PunchInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>A punch sent by a reader in a neutral form.</summary>
public sealed record PunchInput
{
    /// <summary>The punch type of a meal.</summary>
    public const string MealPunch = "Meal";

    /// <summary>Gets the identifier of the punch for the reader: it makes the import repeatable.</summary>
    public Optional<string?> ExternalId { get; init; }

    /// <summary>Gets the code of the badge, when the reader does not know the user.</summary>
    public Optional<string?> BadgeCode { get; init; }

    /// <summary>Gets the user, when the reader knows it.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the instant, in local time or with an offset.</summary>
    public Optional<string?> OccurredAt { get; init; }

    /// <summary>Gets the kind: In, Out, BreakStart, BreakEnd or Meal.</summary>
    public Optional<string?> PunchType { get; init; }

    /// <summary>Gets the kind of meal of a meal punch.</summary>
    public Optional<string?> MealType { get; init; }
}

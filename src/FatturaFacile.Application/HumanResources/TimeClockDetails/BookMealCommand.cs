// <copyright file="BookMealCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>
/// Books a meal for now, once per user, day and kind. A booking for somebody else or in the past is for the owners and
/// administrators of the company.
/// </summary>
public sealed record BookMealCommand : ICommand<MealBookingDto>, ITransactionalRequest
{
    /// <summary>Gets the user, or null for the current user.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the kind of meal.</summary>
    public Optional<string?> MealType { get; init; }

    /// <summary>Gets the instant, in local time or with an offset (now when missing).</summary>
    public Optional<string?> OccurredAt { get; init; }

    /// <summary>Gets the source.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}

// <copyright file="ClmObligationFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// The fields an obligation is created or changed with. A field that was not sent, or was sent empty, keeps its value on a
/// change (the legacy "array_filter").
/// </summary>
public abstract record ClmObligationFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the kind of obligation, see "ClmObligationTypes".</summary>
    public Optional<string?> ObligationType { get; init; }

    /// <summary>Gets the user in charge.</summary>
    public Optional<Guid?> OwnerUserId { get; init; }

    /// <summary>Gets the due day.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the recurrence rule (an iCal RRULE).</summary>
    public Optional<string?> RecurrenceRule { get; init; }

    /// <summary>Gets the state, see "ClmObligationStatuses"; a new obligation is always pending.</summary>
    public Optional<string?> Status { get; init; }
}

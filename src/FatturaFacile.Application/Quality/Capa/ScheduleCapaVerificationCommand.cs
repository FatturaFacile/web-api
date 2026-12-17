// <copyright file="ScheduleCapaVerificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Plans or moves the effectiveness check of an action.</summary>
public sealed record ScheduleCapaVerificationCommand : ICommand<CapaActionDto>, ITransactionalRequest
{
    /// <summary>Gets the action.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date of the check.</summary>
    public Optional<DateOnly?> EffectivenessCheckDueDate { get; init; }

    /// <summary>Gets the days from completion to the check.</summary>
    public Optional<int?> VerificationDelayDays { get; init; }

    /// <summary>Gets the verification criteria.</summary>
    public Optional<string?> VerificationCriteria { get; init; }
}

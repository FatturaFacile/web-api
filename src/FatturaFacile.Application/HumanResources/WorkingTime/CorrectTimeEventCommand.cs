// <copyright file="CorrectTimeEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Corrects a clock event: the original is voided and a replacement is linked to it.</summary>
public sealed record CorrectTimeEventCommand : ICommand<ClockEventDto>, ITransactionalRequest
{
    /// <summary>Gets the event.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new instant, in local time or with an offset.</summary>
    public Optional<string?> OccurredAt { get; init; }

    /// <summary>Gets the new kind.</summary>
    public Optional<string?> EventType { get; init; }

    /// <summary>Gets the source of the correction (manual when missing).</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the new note.</summary>
    public Optional<string?> Note { get; init; }

    /// <summary>Gets the new work location.</summary>
    public Optional<string?> WorkLocation { get; init; }

    /// <summary>Gets the new note on the work location.</summary>
    public Optional<string?> WorkLocationNote { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}

// <copyright file="DeleteTimeEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Deletes a clock event: it stays in the database with who deleted it and why.</summary>
public sealed record DeleteTimeEventCommand : ICommand<ClockEventDto>, ITransactionalRequest
{
    /// <summary>Gets the event.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}

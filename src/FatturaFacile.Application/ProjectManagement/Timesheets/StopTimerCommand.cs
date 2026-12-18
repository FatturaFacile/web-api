// <copyright file="StopTimerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Stops the timer of the caller and logs its time.</summary>
public sealed record StopTimerCommand : ICommand<TimerStoppedDto>, ITransactionalRequest
{
    /// <summary>Gets the note replacing the one of the start.</summary>
    public Optional<string?> Description { get; init; }
}

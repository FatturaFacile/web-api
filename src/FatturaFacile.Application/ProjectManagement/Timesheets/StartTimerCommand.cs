// <copyright file="StartTimerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Starts the timer of the caller, logging the running one first.</summary>
public sealed record StartTimerCommand : ICommand<TimerDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }

    /// <summary>Gets the ticket.</summary>
    public Optional<Guid?> TicketId { get; init; }

    /// <summary>Gets the activity type.</summary>
    public Optional<string?> ActivityTypeCode { get; init; }

    /// <summary>Gets a value indicating whether the time is billed.</summary>
    public Optional<bool?> IsBillable { get; init; }

    /// <summary>Gets what is being done.</summary>
    public Optional<string?> Description { get; init; }
}

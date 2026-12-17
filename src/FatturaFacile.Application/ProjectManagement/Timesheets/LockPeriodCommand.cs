// <copyright file="LockPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Locks an approved week.</summary>
public sealed record LockPeriodCommand : ICommand<TimesheetPeriodDto>, ITransactionalRequest
{
    /// <summary>Gets the week.</summary>
    public Guid PeriodId { get; init; }
}

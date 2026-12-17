// <copyright file="ApprovePeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Approves one week as line manager.</summary>
public sealed record ApprovePeriodCommand : ICommand<TimesheetPeriodDto>, ITransactionalRequest
{
    /// <summary>Gets the week.</summary>
    public Guid PeriodId { get; init; }
}

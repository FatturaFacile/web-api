// <copyright file="RejectPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Sends one week back to the employee.</summary>
public sealed record RejectPeriodCommand : ICommand<TimesheetPeriodDto>, ITransactionalRequest
{
    /// <summary>Gets the week.</summary>
    public Guid PeriodId { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}

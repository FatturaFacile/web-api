// <copyright file="ApproveTimesheetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>Approves a timesheet; approving an approved timesheet changes nothing.</summary>
public sealed record ApproveTimesheetCommand : ICommand<TimesheetDto>, ITransactionalRequest
{
    /// <summary>Gets the timesheet.</summary>
    public Guid Id { get; init; }
}

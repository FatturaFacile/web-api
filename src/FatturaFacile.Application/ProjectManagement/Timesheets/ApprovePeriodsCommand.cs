// <copyright file="ApprovePeriodsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Approves weeks as line manager.</summary>
public sealed record ApprovePeriodsCommand : ICommand<ApprovedCountDto>, ITransactionalRequest
{
    /// <summary>Gets the weeks.</summary>
    public IReadOnlyList<Guid> PeriodIds { get; init; } = [];
}

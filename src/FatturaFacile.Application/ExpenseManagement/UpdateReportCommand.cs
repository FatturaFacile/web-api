// <copyright file="UpdateReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Edits a draft or rejected expense report; a field that is not sent keeps its value.</summary>
/// <param name="Id">The report.</param>
/// <param name="Title">The title.</param>
/// <param name="EmployeeId">The employee the report is for (managers only).</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Currency">The currency.</param>
public sealed record UpdateReportCommand(Guid Id, string? Title, Guid? EmployeeId, Guid? CostCenterId, DateOnly? PeriodStart, DateOnly? PeriodEnd, string? Currency)
    : ICommand<ExpenseClaimDto>, ITransactionalRequest;

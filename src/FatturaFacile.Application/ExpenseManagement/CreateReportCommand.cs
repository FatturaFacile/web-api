// <copyright file="CreateReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Opens a draft expense report.</summary>
/// <param name="Title">The title.</param>
/// <param name="EmployeeId">The employee the report is for (managers only; the others open their own).</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Currency">The currency; the base currency of the company when missing.</param>
public sealed record CreateReportCommand(string? Title, Guid? EmployeeId, Guid? CostCenterId, DateOnly? PeriodStart, DateOnly? PeriodEnd, string? Currency)
    : ICommand<ExpenseClaimDto>, ITransactionalRequest;

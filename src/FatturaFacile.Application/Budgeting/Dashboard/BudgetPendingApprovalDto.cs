// <copyright file="BudgetPendingApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>A version waiting for approval.</summary>
/// <param name="Id">The version.</param>
/// <param name="Name">The name.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="SubmittedAt">When it was submitted.</param>
public sealed record BudgetPendingApprovalDto(Guid Id, string Name, int FiscalYear, DateTime? SubmittedAt);

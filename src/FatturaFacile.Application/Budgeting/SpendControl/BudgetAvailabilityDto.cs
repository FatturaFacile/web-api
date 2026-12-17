// <copyright file="BudgetAvailabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Available budget of a scope.</summary>
/// <param name="VersionId">The governing version.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="HasBudget">Whether the scope has budget lines.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Budget">The budget.</param>
/// <param name="Actual">The posted costs.</param>
/// <param name="Committed">The open commitments.</param>
/// <param name="Available">What is left.</param>
/// <param name="UtilizationPercent">Used percentage.</param>
public sealed record BudgetAvailabilityDto(Guid? VersionId, int FiscalYear, bool HasBudget, string Currency, string Budget, string Actual, string Committed, string Available, string? UtilizationPercent);

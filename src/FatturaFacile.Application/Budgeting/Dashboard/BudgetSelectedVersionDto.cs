// <copyright file="BudgetSelectedVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>The version the dashboard reports on.</summary>
/// <param name="Id">The version.</param>
/// <param name="Name">The name.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="Status">The status.</param>
/// <param name="VersionType">The type.</param>
/// <param name="Currency">The currency.</param>
public sealed record BudgetSelectedVersionDto(Guid Id, string Name, int FiscalYear, string Status, string VersionType, string Currency);

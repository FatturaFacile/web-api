// <copyright file="ConstructionReportFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The query string of the construction reports.</summary>
/// <param name="AgreementCode">The code of the collective agreement.</param>
/// <param name="AccountingYear">The accounting year.</param>
/// <param name="EmployeeId">The employee.</param>
public sealed record ConstructionReportFields(string? AgreementCode, int? AccountingYear, Guid? EmployeeId);

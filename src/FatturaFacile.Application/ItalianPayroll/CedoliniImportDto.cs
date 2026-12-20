// <copyright file="CedoliniImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Payslips;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The result of the import of the payslip bundle of a month.</summary>
/// <param name="TotalPages">The pages of the bundle.</param>
/// <param name="MatchedPages">The pages that were given to an employee.</param>
/// <param name="EmployeesMatched">The employees that received a payslip.</param>
/// <param name="Unmatched">The pages that could not be given to an employee.</param>
public sealed record CedoliniImportDto(int TotalPages, int MatchedPages, int EmployeesMatched, IReadOnlyList<UnmatchedPageDto> Unmatched);

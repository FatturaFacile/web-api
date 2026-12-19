// <copyright file="ExpenseLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The reference data a client needs to enter an expense report.</summary>
/// <param name="Categories">The categories.</param>
/// <param name="Statuses">The report statuses.</param>
/// <param name="PaymentMethods">The payment methods.</param>
/// <param name="CalculationSources">The sources of a mileage rate.</param>
/// <param name="DestinationTypes">The destinations of a per-diem allowance.</param>
/// <param name="AllowanceMethods">The allowance methods.</param>
/// <param name="ReconciliationStatuses">The reconciliation statuses of a card statement line.</param>
/// <param name="Jurisdiction">The fiscal jurisdiction of the company.</param>
/// <param name="FiscalNoticeCodes">The fiscal notices of the jurisdiction.</param>
/// <param name="BaseCurrency">The base currency of the company.</param>
/// <param name="Employees">The employees the user may claim for.</param>
public sealed record ExpenseLookupsDto(
    IReadOnlyList<ExpenseCategoryDto> Categories,
    IReadOnlyList<string> Statuses,
    IReadOnlyList<string> PaymentMethods,
    IReadOnlyList<string> CalculationSources,
    IReadOnlyList<string> DestinationTypes,
    IReadOnlyList<string> AllowanceMethods,
    IReadOnlyList<string> ReconciliationStatuses,
    string Jurisdiction,
    IReadOnlyList<string> FiscalNoticeCodes,
    string BaseCurrency,
    IReadOnlyList<ExpenseEmployeeDto> Employees);

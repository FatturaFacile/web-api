// <copyright file="KpiLedgerLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A counted journal line with its entry and account.</summary>
/// <param name="EntryId">The entry id.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="Date">The date.</param>
/// <param name="Description">The description.</param>
/// <param name="Status">The status.</param>
/// <param name="CompanyId">The company id.</param>
/// <param name="CostCenterId">The cost center id.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="ReportingClass">The reporting class.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record KpiLedgerLine(Guid EntryId, string EntryNumber, DateOnly Date, string Description, string Status, Guid? CompanyId, Guid? CostCenterId, string AccountType, string? ReportingClass, decimal Debit, decimal Credit);

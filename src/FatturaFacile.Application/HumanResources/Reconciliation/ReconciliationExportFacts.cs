// <copyright file="ReconciliationExportFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Everything an export of a locked month is written from.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="From">The first day, as yyyy-MM-dd.</param>
/// <param name="To">The last day, as yyyy-MM-dd.</param>
/// <param name="CompanyName">The legal name of the company.</param>
/// <param name="CompanyUid">The business identification number of the company.</param>
/// <param name="LockedAt">The instant of the lock, in ISO 8601.</param>
/// <param name="BlockingCount">The blocking anomalies at lock time.</param>
/// <param name="WarningCount">The warnings at lock time.</param>
/// <param name="Overridden">Whether blocking anomalies were overridden.</param>
/// <param name="Employees">The employees of the export, with their payable hours.</param>
/// <param name="Totals">The payable hours of those employees.</param>
/// <param name="Details">The details of the employees the Swiss declaration needs.</param>
public sealed record ReconciliationExportFacts(
    int Year,
    int Month,
    string From,
    string To,
    string CompanyName,
    string CompanyUid,
    string LockedAt,
    int BlockingCount,
    int WarningCount,
    bool Overridden,
    IReadOnlyList<ReconciliationEmployeeDto> Employees,
    PayableHoursDto Totals,
    IReadOnlyDictionary<Guid, ReconciliationEmployeeDetail> Details);

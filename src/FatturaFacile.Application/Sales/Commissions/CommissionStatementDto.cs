// <copyright file="CommissionStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// A commission statement, as the invoicing API returns it (the amounts are decimal strings, as the Laravel API sends them).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="SalesRepresentativeId">The representative the statement is for.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="TotalBase">The total of the bases of the commissions.</param>
/// <param name="TotalCommission">The total of the commissions.</param>
/// <param name="Status">The status ("draft", "approved" or "paid").</param>
/// <param name="ApprovedBy">The user who approved the statement.</param>
/// <param name="ApprovedAt">The time of the approval.</param>
/// <param name="PaidAt">The time of the payment.</param>
/// <param name="LedgerStatus">The ledger status ("not_posted", "pending" or "posted").</param>
/// <param name="JournalEntryId">The journal entry of the accrual.</param>
/// <param name="LedgerError">The reason the ledger refused the accrual.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record CommissionStatementDto(
    Guid Id,
    Guid SalesRepresentativeId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TotalBase,
    [property: FixedScaleDecimal(2)] decimal TotalCommission,
    string Status,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    DateTime? PaidAt,
    string LedgerStatus,
    Guid? JournalEntryId,
    string? LedgerError,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Gets the commissions of the statement; only the creation of a statement loads them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SalesCommissionDto>? Commissions { get; init; }
}

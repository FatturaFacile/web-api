// <copyright file="CustomerSubledgerItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Subledgers;

/// <summary>
/// An open item of the customer subledger (Laravel "CustomerLedger").
/// </summary>
/// <param name="Id">The item identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="JournalEntryId">The journal that posted the item.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OriginalAmount">The amount posted with four decimals.</param>
/// <param name="OpenAmount">The amount still open with four decimals.</param>
/// <param name="Currency">The ISO currency code.</param>
/// <param name="Status">The status.</param>
/// <param name="DunningLevel">The dunning level reached.</param>
/// <param name="LastDunningDate">The date of the last dunning.</param>
/// <param name="CreatedAt">When the item was created.</param>
/// <param name="UpdatedAt">When the item was last changed.</param>
public sealed record CustomerSubledgerItemDto(
    Guid Id,
    Guid? TenantId,
    Guid? CompanyId,
    Guid CustomerId,
    Guid JournalEntryId,
    DateOnly PostingDate,
    DateOnly DueDate,
    string OriginalAmount,
    string OpenAmount,
    string Currency,
    string Status,
    int DunningLevel,
    DateOnly? LastDunningDate,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

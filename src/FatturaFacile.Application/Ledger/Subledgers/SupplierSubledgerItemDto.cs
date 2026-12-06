// <copyright file="SupplierSubledgerItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Subledgers;

/// <summary>
/// An open item of the supplier subledger (Laravel "SupplierLedger").
/// </summary>
/// <param name="Id">The item identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="JournalEntryId">The journal that posted the item.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OriginalAmount">The amount posted with four decimals.</param>
/// <param name="OpenAmount">The amount still open with four decimals.</param>
/// <param name="Currency">The ISO currency code.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">When the item was created.</param>
/// <param name="UpdatedAt">When the item was last changed.</param>
public sealed record SupplierSubledgerItemDto(
    Guid Id,
    Guid? TenantId,
    Guid? CompanyId,
    Guid SupplierId,
    Guid JournalEntryId,
    DateOnly PostingDate,
    DateOnly DueDate,
    string OriginalAmount,
    string OpenAmount,
    string Currency,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

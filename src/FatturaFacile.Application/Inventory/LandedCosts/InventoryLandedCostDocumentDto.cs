// <copyright file="InventoryLandedCostDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// A landed cost document (the legacy "LandedCostDocumentResource"). A draft shows the live allocation preview, an applied document the
/// stored shares.
/// </summary>
/// <param name="Id">The document.</param>
/// <param name="Number">The number.</param>
/// <param name="Status">The status: "draft", "applied" or "reversed".</param>
/// <param name="CostType">The cost type.</param>
/// <param name="AllocationKey">The allocation key.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExchangeRate">The rate to the company currency.</param>
/// <param name="TotalAmount">The amount.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="SupplierInvoiceId">The supplier invoice.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Receipts">The receipts the cost is spread over.</param>
/// <param name="Allocations">The shares.</param>
/// <param name="JournalEntryId">The ledger entry.</param>
/// <param name="AppliedAt">When it was applied.</param>
/// <param name="ReversalOfId">The document it reverses.</param>
/// <param name="ReversedAt">When it was reversed.</param>
/// <param name="ReversalReason">Why it was reversed.</param>
/// <param name="Revaluation">The revaluation it made.</param>
/// <param name="CreatedBy">The author.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it last changed.</param>
public sealed record InventoryLandedCostDocumentDto(
    Guid Id,
    string Number,
    string Status,
    string CostType,
    string AllocationKey,
    string Currency,
    decimal ExchangeRate,
    decimal TotalAmount,
    string DocumentDate,
    Guid? SupplierInvoiceId,
    string? Notes,
    IReadOnlyList<LandedCostReceiptDto> Receipts,
    IReadOnlyList<LandedCostAllocationDto> Allocations,
    Guid? JournalEntryId,
    DateTime? AppliedAt,
    Guid? ReversalOfId,
    DateTime? ReversedAt,
    string? ReversalReason,
    LandedCostRevaluationDto? Revaluation,
    Guid? CreatedBy,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

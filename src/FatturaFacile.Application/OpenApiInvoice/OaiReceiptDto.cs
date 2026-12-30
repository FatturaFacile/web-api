// <copyright file="OaiReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A receipt or e-receipt.</summary>
public sealed record OaiReceiptDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind: "receipt" or "e-receipt".</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the identifier at the service.</summary>
    public string? RemoteId { get; init; }

    /// <summary>Gets the fiscal identifier.</summary>
    public string? FiscalId { get; init; }

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the document number.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the date of the document.</summary>
    public DateTime? DocumentDate { get; init; }

    /// <summary>Gets the total.</summary>
    [FixedScaleDecimal(2)]
    public decimal? TotalAmount { get; init; }

    /// <summary>Gets the sale a return or void refers to.</summary>
    public string? ParentReceiptId { get; init; }

    /// <summary>Gets the store.</summary>
    public string? StoreId { get; init; }

    /// <summary>Gets the cash register.</summary>
    public string? CrId { get; init; }

    /// <summary>Gets the cashier.</summary>
    public string? CashierId { get; init; }

    /// <summary>Gets a value indicating whether it can be voided.</summary>
    public bool IsVoidable { get; init; }

    /// <summary>Gets a value indicating whether products can be returned.</summary>
    public bool IsReturnable { get; init; }

    /// <summary>Gets the products.</summary>
    public JsonElement? Items { get; init; }

    /// <summary>Gets the error code.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the error message.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets when the receipt was flagged for the night queue.</summary>
    public DateTime? QueuedWindowNoticeAt { get; init; }

    /// <summary>Gets when the service last answered.</summary>
    public DateTime? LastSyncedAt { get; init; }

    /// <summary>Gets when the row was created.</summary>
    public DateTime CreatedAt { get; init; }
}

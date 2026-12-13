// <copyright file="ActiveBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>A remittance that still holds a credit line.</summary>
public sealed record ActiveBatchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the progressive number.</summary>
    public int BatchNumber { get; init; }

    /// <summary>Gets the type.</summary>
    public string BatchType { get; init; } = string.Empty;

    /// <summary>Gets the accounting mode.</summary>
    public string AccountingMode { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the total.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the advanced amount.</summary>
    public decimal AdvanceAmount { get; init; }
}

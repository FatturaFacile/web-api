// <copyright file="AllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>What an effect settles.</summary>
public sealed record AllocationDto
{
    /// <summary>Gets the allocation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets what is settled.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the covered installment.</summary>
    public Guid? InvoiceInstallmentId { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the supplier open item.</summary>
    public Guid? ApOpenItemId { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets a value indicating whether the allocation still stands.</summary>
    public bool Covered { get; init; }

    /// <summary>Gets when the allocation was undone.</summary>
    public DateTime? ReversedAt { get; init; }
}

// <copyright file="TaxF24LineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A line of a delegation.</summary>
public sealed record TaxF24LineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the section.</summary>
    public string Section { get; init; } = string.Empty;

    /// <summary>Gets the codice tributo.</summary>
    public string TaxCode { get; init; } = string.Empty;

    /// <summary>Gets the office code.</summary>
    public string? EntityCode { get; init; }

    /// <summary>Gets the instalment or month.</summary>
    public string? Installment { get; init; }

    /// <summary>Gets the reference number.</summary>
    public string? ReferenceNumber { get; init; }

    /// <summary>Gets the reference year.</summary>
    public string? ReferenceYear { get; init; }

    /// <summary>Gets the amount paid.</summary>
    public decimal DebitAmount { get; init; }

    /// <summary>Gets the amount offset.</summary>
    public decimal CreditAmount { get; init; }

    /// <summary>Gets the origin.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the source record.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the credit used.</summary>
    public Guid? TaxCreditId { get; init; }

    /// <summary>Gets the ravvedimento calculation.</summary>
    public Guid? RavvedimentoReferenceId { get; init; }

    /// <summary>Gets the order.</summary>
    public int Position { get; init; }
}

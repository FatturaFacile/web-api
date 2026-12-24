// <copyright file="CalculateTaxSwissLateCostQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Computes the interest of a late payment of a Swiss tax.</summary>
public sealed record CalculateTaxSwissLateCostQuery : IQuery<TaxSwissLateCostDto>
{
    /// <summary>Gets the tax year.</summary>
    public int? TaxYear { get; init; }

    /// <summary>Gets the authority level.</summary>
    public string? AuthorityLevel { get; init; }

    /// <summary>Gets the canton.</summary>
    public string? CantonCode { get; init; }

    /// <summary>Gets the VAT method.</summary>
    public string? VatMethod { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaymentDate { get; init; }
}

// <copyright file="PayrollFilingPaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A line of the F24 payment form.</summary>
public sealed record PayrollFilingPaymentDto
{
    /// <summary>Gets the tax code of the payment.</summary>
    public string TaxCode { get; init; } = string.Empty;

    /// <summary>Gets what the payment is for.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the amount with two decimals.</summary>
    public string Amount { get; init; } = "0.00";
}

// <copyright file="TaxCreditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A tax credit of the drawer.</summary>
public sealed record TaxCreditDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the codice tributo.</summary>
    public string TaxCode { get; init; } = string.Empty;

    /// <summary>Gets the kind of credit.</summary>
    public string CreditType { get; init; } = string.Empty;

    /// <summary>Gets the year the credit accrued.</summary>
    public int CreditYear { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the accrued amount.</summary>
    public decimal OriginalAmount { get; init; }

    /// <summary>Gets the reserved amount.</summary>
    public decimal UsedAmount { get; init; }

    /// <summary>Gets the amount still available.</summary>
    public decimal ResidualAmount { get; init; }

    /// <summary>Gets the first day of use.</summary>
    public DateOnly? AvailableFrom { get; init; }

    /// <summary>Gets the last day of use.</summary>
    public DateOnly? ExpiresOn { get; init; }

    /// <summary>Gets the origin.</summary>
    public string Source { get; init; } = string.Empty;
}

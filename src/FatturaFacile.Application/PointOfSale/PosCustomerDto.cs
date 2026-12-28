// <copyright file="PosCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A customer row as cached by the tills.</summary>
public sealed record PosCustomerDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>Gets the VAT number.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the tax code.</summary>
    public string? FiscalCode { get; init; }

    /// <summary>Gets the SDI code.</summary>
    public string? SdiCode { get; init; }

    /// <summary>Gets the certified e-mail.</summary>
    public string? Pec { get; init; }

    /// <summary>Gets the Swiss UID.</summary>
    public string? UidNumber { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the e-mail.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the price list.</summary>
    public Guid? PriceListId { get; init; }
}

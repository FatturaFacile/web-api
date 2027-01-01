// <copyright file="ConsignmentRegisterEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A line of the register.
/// </summary>
public sealed record ConsignmentRegisterEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the progressive number.</summary>
    public required int EntryNumber { get; init; }

    /// <summary>Gets the date.</summary>
    public required DateOnly EntryDate { get; init; }

    /// <summary>Gets the movement type.</summary>
    public required string MovementType { get; init; }

    /// <summary>Gets the direction.</summary>
    public required string Direction { get; init; }

    /// <summary>Gets the partner.</summary>
    public required Guid PartnerId { get; init; }

    /// <summary>Gets the partner name.</summary>
    public string? PartnerName { get; init; }

    /// <summary>Gets the partner VAT number.</summary>
    public string? PartnerVatNumber { get; init; }

    /// <summary>Gets the partner country.</summary>
    public string? PartnerCountry { get; init; }

    /// <summary>Gets the delivery note number.</summary>
    public string? DdtNumber { get; init; }

    /// <summary>Gets the delivery note date.</summary>
    public DateOnly? DdtDate { get; init; }

    /// <summary>Gets the product.</summary>
    public required Guid ProductId { get; init; }

    /// <summary>Gets the product name.</summary>
    public string? ProductName { get; init; }

    /// <summary>Gets the SKU.</summary>
    public string? Sku { get; init; }

    /// <summary>Gets the batch or serial number.</summary>
    public string? BatchOrSerialNumber { get; init; }

    /// <summary>Gets the loaded quantity.</summary>
    public required decimal QuantityLoaded { get; init; }

    /// <summary>Gets the unloaded quantity.</summary>
    public required decimal QuantityUnloaded { get; init; }

    /// <summary>Gets the returned quantity.</summary>
    public required decimal QuantityReturned { get; init; }

    /// <summary>Gets the invoice or order number.</summary>
    public string? InvoiceReference { get; init; }

    /// <summary>Gets the INTRA section.</summary>
    public string? IntrastatSection { get; init; }

    /// <summary>Gets the translated fiscal note.</summary>
    public string? FiscalNote { get; init; }
}

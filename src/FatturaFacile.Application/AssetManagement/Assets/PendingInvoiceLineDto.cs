// <copyright file="PendingInvoiceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>A supplier invoice line waiting to be registered as an asset; the total is a decimal string.</summary>
public sealed record PendingInvoiceLineDto
{
    /// <summary>Gets the identifier of the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the supplier invoice.</summary>
    public Guid PassiveInvoiceId { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the name of the supplier.</summary>
    public string? SupplierName { get; init; }

    /// <summary>Gets the description of the line.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the net total of the line.</summary>
    public string LineTotal { get; init; } = "0.00";

    /// <summary>Gets the currency of the invoice.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the line is flagged as a capital good.</summary>
    public bool IsCapitalAsset { get; init; }

    /// <summary>Gets the category suggested for the asset.</summary>
    public Guid? AssetCategoryId { get; init; }
}

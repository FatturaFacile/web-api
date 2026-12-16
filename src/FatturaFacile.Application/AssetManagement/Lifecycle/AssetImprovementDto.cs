// <copyright file="AssetImprovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>A capitalized improvement of an asset (Laravel "AssetImprovementResource").</summary>
public sealed record AssetImprovementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the improvement number.</summary>
    public string ImprovementNumber { get; init; } = string.Empty;

    /// <summary>Gets the date of the improvement.</summary>
    public DateOnly ImprovementDate { get; init; }

    /// <summary>Gets the capitalized amount.</summary>
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the supplier invoice.</summary>
    public Guid? PurchaseInvoiceId { get; init; }

    /// <summary>Gets the number of the supplier invoice.</summary>
    public string? PurchaseInvoiceNumber { get; init; }

    /// <summary>Gets the months the improvement adds to the useful life.</summary>
    public int ExtendsUsefulLifeMonths { get; init; }

    /// <summary>Gets a value indicating whether the tax book takes the improvement too.</summary>
    public bool AffectsTaxBook { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry the improvement was posted to.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets when the improvement was recorded.</summary>
    public DateTime CreatedAt { get; init; }
}

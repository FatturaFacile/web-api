// <copyright file="CustomsDossierChargeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>A cost or a revenue of a dossier.</summary>
public sealed record CustomsDossierChargeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets "cost" or "revenue".</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a cost is direct.</summary>
    public bool IsDirect { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the VAT rate.</summary>
    public decimal? TaxRate { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierContactId { get; init; }

    /// <summary>Gets the assessment decision the cost came from.</summary>
    public Guid? AssessmentDecisionId { get; init; }

    /// <summary>Gets the invoice that billed the revenue.</summary>
    public Guid? InvoiceId { get; init; }
}

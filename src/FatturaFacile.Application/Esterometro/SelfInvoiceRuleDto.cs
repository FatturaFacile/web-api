// <copyright file="SelfInvoiceRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>A classification rule (Laravel "SelfInvoiceRuleResource").</summary>
public sealed record SelfInvoiceRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company; <see langword="null"/> for a global rule.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets a value indicating whether the rule is global and read-only.</summary>
    public bool IsGlobal { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the document type the rule suggests.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the supplier region.</summary>
    public string SupplierRegion { get; init; } = string.Empty;

    /// <summary>Gets the supplier country.</summary>
    public string? SupplierCountryCode { get; init; }

    /// <summary>Gets the transaction nature.</summary>
    public string TransactionNature { get; init; } = string.Empty;

    /// <summary>Gets the prefix of the VAT nature of the supplier invoice.</summary>
    public string? SourceVatNaturePrefix { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal DefaultVatRate { get; init; }

    /// <summary>Gets the VAT nature of a line without VAT.</summary>
    public string? DefaultVatNature { get; init; }

    /// <summary>Gets the percentage of the VAT that can be deducted.</summary>
    public decimal DefaultDeductibilityPercent { get; init; }

    /// <summary>Gets the issuer of the document.</summary>
    public string SoggettoEmittente { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets the legal reference.</summary>
    public string? LegalReference { get; init; }

    /// <summary>Gets a value indicating whether the rule is used.</summary>
    public bool IsActive { get; init; }
}

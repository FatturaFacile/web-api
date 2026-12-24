// <copyright file="CustomsDossierCharge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A cost or a revenue of a dossier ("customs_dossier_charges").</summary>
public sealed class CustomsDossierCharge : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dossier.</summary>
    public Guid DossierId { get; set; }

    /// <summary>Gets or sets the kind, see <see cref="CustomsChargeKinds"/>.</summary>
    public string Kind { get; set; } = CustomsChargeKinds.Cost;

    /// <summary>Gets or sets the category, see <see cref="CustomsChargeCategories"/>.</summary>
    public string Category { get; set; } = CustomsChargeCategories.Other;

    /// <summary>Gets or sets a value indicating whether a cost is direct.</summary>
    public bool IsDirect { get; set; } = true;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount; negative for a refund.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the ISO 4217 currency, that of the dossier.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the VAT rate a revenue is billed with.</summary>
    public decimal? TaxRate { get; set; }

    /// <summary>Gets or sets the supplier of a cost.</summary>
    public Guid? SupplierContactId { get; set; }

    /// <summary>Gets or sets the assessment decision the cost came from.</summary>
    public Guid? AssessmentDecisionId { get; set; }

    /// <summary>Gets or sets the consolidation the freight share came from.</summary>
    public Guid? ConsolidationId { get; set; }

    /// <summary>Gets or sets the invoice that billed the revenue.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

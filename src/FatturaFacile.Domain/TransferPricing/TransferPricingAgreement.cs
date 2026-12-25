// <copyright file="TransferPricingAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>A service contract between the provider entity (the tenant) and a recipient entity of the group (table "tp_intercompany_agreements").</summary>
public sealed class TransferPricingAgreement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid? GroupId { get; set; }

    /// <summary>Gets or sets the company of the provider.</summary>
    public Guid? ProviderCompanyId { get; set; }

    /// <summary>Gets or sets the provider entity.</summary>
    public Guid ProviderTenantId { get; set; }

    /// <summary>Gets or sets the company of the recipient.</summary>
    public Guid? RecipientCompanyId { get; set; }

    /// <summary>Gets or sets the recipient entity.</summary>
    public Guid RecipientTenantId { get; set; }

    /// <summary>Gets or sets the customer contact of the recipient in the books of the provider.</summary>
    public Guid? RecipientContactId { get; set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string ContractCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the service category.</summary>
    public string ServiceCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the OECD method.</summary>
    public string TpMethod { get; set; } = "COST_PLUS";

    /// <summary>Gets or sets the contractual mark-up percentage.</summary>
    public decimal MarkupPercentage { get; set; } = 5m;

    /// <summary>Gets or sets the allocation driver.</summary>
    public string AllocationDriver { get; set; } = "HEADCOUNT";

    /// <summary>Gets or sets the certified value of the driver.</summary>
    public DriverCertification? DriverCertifiedValues { get; set; }

    /// <summary>Gets or sets the description of the benefit.</summary>
    public string? BenefitTestDescription { get; set; }

    /// <summary>Gets or sets a value indicating whether the benefit test is verified.</summary>
    public bool BenefitTestVerified { get; set; }

    /// <summary>Gets or sets the benefit test checklist.</summary>
    public IReadOnlyList<BenefitCheck>? BenefitTestChecklist { get; set; }

    /// <summary>Gets or sets the shared cost centers the agreement recharges.</summary>
    public IReadOnlyList<Guid>? SharedCostCenterIds { get; set; }

    /// <summary>Gets or sets the cost classification rules.</summary>
    public IReadOnlyList<CostClassificationRule>? ClassificationRules { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the cross-border axis.</summary>
    public string JurisdictionAxis { get; set; } = "CH_IT";

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly EffectiveFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = TransferPricingVocabulary.Draft;

    /// <summary>Gets or sets the storage path of the signed contract.</summary>
    public string? ContractAttachmentPath { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

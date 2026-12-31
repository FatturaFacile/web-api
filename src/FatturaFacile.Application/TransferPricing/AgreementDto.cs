// <copyright file="AgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An intercompany agreement; percentages are decimal strings.</summary>
public sealed record AgreementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the consolidation group.</summary>
    public Guid? GroupId { get; init; }

    /// <summary>Gets the company of the provider.</summary>
    public Guid? ProviderCompanyId { get; init; }

    /// <summary>Gets the provider entity.</summary>
    public Guid ProviderTenantId { get; init; }

    /// <summary>Gets the name of the provider entity.</summary>
    public string? ProviderName { get; init; }

    /// <summary>Gets the company of the recipient.</summary>
    public Guid? RecipientCompanyId { get; init; }

    /// <summary>Gets the recipient entity.</summary>
    public Guid RecipientTenantId { get; init; }

    /// <summary>Gets the name of the recipient entity.</summary>
    public string? RecipientName { get; init; }

    /// <summary>Gets the contact of the recipient.</summary>
    public Guid? RecipientContactId { get; init; }

    /// <summary>Gets the code.</summary>
    public string ContractCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the service category.</summary>
    public string ServiceCategory { get; init; } = string.Empty;

    /// <summary>Gets the OECD method.</summary>
    public string TpMethod { get; init; } = string.Empty;

    /// <summary>Gets the mark-up percentage.</summary>
    public string MarkupPercentage { get; init; } = string.Empty;

    /// <summary>Gets the allocation driver.</summary>
    public string AllocationDriver { get; init; } = string.Empty;

    /// <summary>Gets the certified value of the driver.</summary>
    public DriverCertificationDto? DriverCertifiedValues { get; init; }

    /// <summary>Gets the description of the benefit.</summary>
    public string? BenefitTestDescription { get; init; }

    /// <summary>Gets a value indicating whether the benefit test is verified.</summary>
    public bool BenefitTestVerified { get; init; }

    /// <summary>Gets the benefit test checklist.</summary>
    public IReadOnlyList<BenefitCheckDto>? BenefitTestChecklist { get; init; }

    /// <summary>Gets the shared cost centers.</summary>
    public IReadOnlyList<Guid> SharedCostCenterIds { get; init; } = [];

    /// <summary>Gets the classification rules.</summary>
    public IReadOnlyList<ClassificationRuleDto>? ClassificationRules { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the VAT rate.</summary>
    public string VatRate { get; init; } = string.Empty;

    /// <summary>Gets the cross-border axis.</summary>
    public string JurisdictionAxis { get; init; } = string.Empty;

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the storage path of the signed contract.</summary>
    public string? ContractAttachmentPath { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}

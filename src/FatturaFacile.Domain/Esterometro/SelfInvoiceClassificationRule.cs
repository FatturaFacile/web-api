// <copyright file="SelfInvoiceClassificationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Esterometro;

/// <summary>
/// A rule that tells which self-invoice type applies and which VAT it carries, table "self_invoice_classification_rules" (Laravel
/// "SelfInvoiceClassificationRule"). A rule without a tenant is a read-only global default; a rule of the company wins over it.
/// </summary>
public sealed class SelfInvoiceClassificationRule : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code of the rule.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the rule.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the document type the rule suggests, see <see cref="SelfInvoiceDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = SelfInvoiceDocumentTypes.Td17;

    /// <summary>Gets or sets the supplier region, see <see cref="EsterometroRegions"/>.</summary>
    public string SupplierRegion { get; set; } = EsterometroRegions.Any;

    /// <summary>Gets or sets the supplier country the rule is limited to.</summary>
    public string? SupplierCountryCode { get; set; }

    /// <summary>Gets or sets the transaction nature, "ANY" for every nature.</summary>
    public string TransactionNature { get; set; } = "ANY";

    /// <summary>Gets or sets the prefix of the VAT nature of the source invoice the rule is limited to.</summary>
    public string? SourceVatNaturePrefix { get; set; }

    /// <summary>Gets or sets the VAT rate of the lines.</summary>
    public decimal DefaultVatRate { get; set; } = 22m;

    /// <summary>Gets or sets the VAT nature of a line without VAT.</summary>
    public string? DefaultVatNature { get; set; }

    /// <summary>Gets or sets the percentage of the VAT that can be deducted.</summary>
    public decimal DefaultDeductibilityPercent { get; set; } = 100m;

    /// <summary>Gets or sets the issuer of the document, "CC" or "TZ".</summary>
    public string SoggettoEmittente { get; set; } = SelfInvoiceDocumentTypes.BuyerIssuer;

    /// <summary>Gets or sets the priority: the lowest number wins.</summary>
    public int Priority { get; set; } = 100;

    /// <summary>Gets or sets the legal reference.</summary>
    public string? LegalReference { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

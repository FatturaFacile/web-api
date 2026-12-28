// <copyright file="TaxPaymentCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A codice tributo of the Modello F24 with its compilation rules ("tpc_tax_codes"); a company row overrides the global one.</summary>
public sealed class TaxPaymentCode : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the F24 section, see <see cref="TaxF24Sections"/>.</summary>
    public string Section { get; set; } = string.Empty;

    /// <summary>Gets or sets the tax group.</summary>
    public string TaxGroup { get; set; } = "other";

    /// <summary>Gets or sets the translation key of the description.</summary>
    public string TranslationKey { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the instalment or region is mandatory.</summary>
    public bool RequiresRateazione { get; set; }

    /// <summary>Gets or sets a value indicating whether the month or period is mandatory.</summary>
    public bool RequiresMese { get; set; }

    /// <summary>Gets or sets a value indicating whether the year is mandatory.</summary>
    public bool RequiresAnno { get; set; }

    /// <summary>Gets or sets a value indicating whether the office or municipality code is mandatory.</summary>
    public bool RequiresCodiceEnte { get; set; }

    /// <summary>Gets or sets a value indicating whether the registration or reference number is mandatory.</summary>
    public bool RequiresMatricola { get; set; }

    /// <summary>Gets or sets a value indicating whether the code can be paid.</summary>
    public bool AllowedDebit { get; set; }

    /// <summary>Gets or sets a value indicating whether the code can be offset.</summary>
    public bool AllowedCredit { get; set; }

    /// <summary>Gets or sets the code of the related penalty.</summary>
    public string? PenaltyTaxCode { get; set; }

    /// <summary>Gets or sets the code of the related interest.</summary>
    public string? InterestTaxCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the code is a ravvedimento penalty or interest code.</summary>
    public bool IsRavvedimentoCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the code is in use.</summary>
    public bool IsActive { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

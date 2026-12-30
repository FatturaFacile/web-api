// <copyright file="TaxVstDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The declaration of a benefit subject to the Swiss Verrechnungssteuer ("tpc_vst_declarations").</summary>
public sealed class TaxVstDeclaration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the ESTV form, see <see cref="TaxVstForms"/>.</summary>
    public string FormCode { get; set; } = TaxVstForms.Form103;

    /// <summary>Gets or sets the tax year.</summary>
    public int TaxYear { get; set; }

    /// <summary>Gets or sets the kind of benefit, see <see cref="TaxVstBenefitTypes"/>.</summary>
    public string BenefitType { get; set; } = TaxVstBenefitTypes.Dividend;

    /// <summary>Gets or sets the beneficiary.</summary>
    public string? BeneficiaryName { get; set; }

    /// <summary>Gets or sets the country of the beneficiary.</summary>
    public string? BeneficiaryCountry { get; set; }

    /// <summary>Gets or sets the day of the resolution.</summary>
    public DateOnly? ResolutionDate { get; set; }

    /// <summary>Gets or sets the due date of the benefit.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the gross benefit.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the tax rate percentage.</summary>
    public decimal RatePercent { get; set; }

    /// <summary>Gets or sets the tax due.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the gross benefit less the tax.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the last day to pay the tax.</summary>
    public DateOnly PaymentDeadline { get; set; }

    /// <summary>Gets or sets the status, see <see cref="TaxVstStatuses"/>.</summary>
    public string Status { get; set; } = TaxVstStatuses.Draft;

    /// <summary>Gets or sets the instant of the filing.</summary>
    public DateTime? DeclaredAt { get; set; }

    /// <summary>Gets or sets the payment date.</summary>
    public DateOnly? PaidOn { get; set; }

    /// <summary>Gets or sets the amount paid.</summary>
    public decimal? PaidAmount { get; set; }

    /// <summary>Gets or sets the reference of the payment.</summary>
    public string? PaymentReference { get; set; }

    /// <summary>Gets or sets the fields of the form as JSON text.</summary>
    public string? FormData { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

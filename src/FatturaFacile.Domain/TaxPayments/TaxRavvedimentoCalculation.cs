// <copyright file="TaxRavvedimentoCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A stored ravvedimento operoso calculation ("tpc_ravvedimento_calculations").</summary>
public sealed class TaxRavvedimentoCalculation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the delegation the rows were added to.</summary>
    public Guid? DelegationId { get; set; }

    /// <summary>Gets or sets the codice tributo that was paid late.</summary>
    public string OriginalTaxCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal OriginalTaxAmount { get; set; }

    /// <summary>Gets or sets the original due date.</summary>
    public DateOnly OriginalDueDate { get; set; }

    /// <summary>Gets or sets the late payment date.</summary>
    public DateOnly PlannedLatePaymentDate { get; set; }

    /// <summary>Gets or sets the days of delay.</summary>
    public int DelayDaysCount { get; set; }

    /// <summary>Gets or sets the sanction regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the reduction tier.</summary>
    public string RavvedimentoTier { get; set; } = string.Empty;

    /// <summary>Gets or sets the code of the band.</summary>
    public string TierRuleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the reduced penalty percentage.</summary>
    public decimal ReducedPenaltyPercentage { get; set; }

    /// <summary>Gets or sets the penalty.</summary>
    public decimal CalculatedPenaltyAmount { get; set; }

    /// <summary>Gets or sets the codice tributo of the penalty.</summary>
    public string PenaltyTaxCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the interest by calendar year, as JSON.</summary>
    public string InterestBreakdown { get; set; } = "[]";

    /// <summary>Gets or sets the interest.</summary>
    public decimal CalculatedInterestAmount { get; set; }

    /// <summary>Gets or sets the codice tributo of the interest.</summary>
    public string? InterestTaxCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the interest is paid with the tax row.</summary>
    public bool InterestAddedToTax { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

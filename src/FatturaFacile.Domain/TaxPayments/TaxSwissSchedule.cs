// <copyright file="TaxSwissSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The installment plan of a Swiss authority and tax year ("tpc_swiss_schedules").</summary>
public sealed class TaxSwissSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the tax year.</summary>
    public int TaxYear { get; set; }

    /// <summary>Gets or sets the canton.</summary>
    public string CantonCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the authority level, see <see cref="TaxSwissAuthorityLevels"/>.</summary>
    public string AuthorityLevel { get; set; } = string.Empty;

    /// <summary>Gets or sets the VAT method.</summary>
    public string VatMethod { get; set; } = TaxpayerSwissVatMethods.NotApplicable;

    /// <summary>Gets or sets the year-to-date profit.</summary>
    public decimal YtdProfit { get; set; }

    /// <summary>Gets or sets the year-to-date capital.</summary>
    public decimal YtdCapital { get; set; }

    /// <summary>Gets or sets the advances paid.</summary>
    public decimal PaidAdvancesTotal { get; set; }

    /// <summary>Gets or sets the estimated final liability.</summary>
    public decimal EstimatedFinalTaxLiability { get; set; }

    /// <summary>Gets or sets the estimate less the advances.</summary>
    public decimal EstimatedBalanceDelta { get; set; }

    /// <summary>Gets or sets the remunerative interest percentage.</summary>
    public decimal CompensatoryInterestRate { get; set; }

    /// <summary>Gets or sets the default interest percentage.</summary>
    public decimal DefaultInterestRate { get; set; }

    /// <summary>Gets or sets the remunerative interest.</summary>
    public decimal RemunerativeInterest { get; set; }

    /// <summary>Gets or sets the default interest.</summary>
    public decimal DefaultInterest { get; set; }

    /// <summary>Gets or sets the remunerative interest less the default interest.</summary>
    public decimal CalculatedInterestDelta { get; set; }

    /// <summary>Gets or sets the day of the last synchronisation.</summary>
    public DateOnly? SyncedOn { get; set; }

    /// <summary>Gets or sets the latest payment order.</summary>
    public Guid? LastPain001ExportId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

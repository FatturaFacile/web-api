// <copyright file="BankCreditLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>
/// A credit facility a bank grants on the receivables (castelletto), the Laravel table "bank_credit_lines".
/// </summary>
public sealed class BankCreditLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the bank account.</summary>
    public Guid CompanyBankAccountId { get; set; }

    /// <summary>Gets or sets the facility, one of <see cref="CreditFacilityTypes"/>.</summary>
    public string FacilityType { get; set; } = CreditFacilityTypes.SbfRiba;

    /// <summary>Gets or sets the granted limit.</summary>
    public decimal GrantedLimitAmount { get; set; }

    /// <summary>Gets or sets the drawn amount.</summary>
    public decimal UtilizedAmount { get; set; }

    /// <summary>Gets or sets the granted limit less the drawn amount.</summary>
    public decimal AvailableAmount { get; set; }

    /// <summary>Gets or sets the yearly interest rate.</summary>
    public decimal InterestRatePercentage { get; set; }

    /// <summary>Gets or sets the commission.</summary>
    public decimal CommissionFeeAmount { get; set; }

    /// <summary>Gets or sets the share of a receivable the bank advances.</summary>
    public decimal AdvancePercentage { get; set; } = 80m;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the line can be drawn.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets the drawn share of the limit, as a percentage with one decimal.</summary>
    public decimal UtilizationPercentage => GrantedLimitAmount > 0m
        ? Math.Round(UtilizedAmount * 100m / GrantedLimitAmount, 1, MidpointRounding.AwayFromZero)
        : 0m;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

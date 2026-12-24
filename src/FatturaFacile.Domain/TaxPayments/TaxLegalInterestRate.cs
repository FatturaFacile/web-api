// <copyright file="TaxLegalInterestRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A statutory legal interest rate ("tpc_legal_interest_rates").</summary>
public sealed class TaxLegalInterestRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity; empty while in force.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the annual rate in percent.</summary>
    public decimal AnnualPercent { get; set; }

    /// <summary>Gets or sets the decree that sets the rate.</summary>
    public string LegalReference { get; set; } = string.Empty;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

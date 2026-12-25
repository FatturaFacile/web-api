// <copyright file="CompanyAccountingSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>The accounts a company uses to book intercompany operations (table "company_accounting_settings").</summary>
public sealed class CompanyAccountingSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the company.</summary>
    public Guid CompanyId { get; set; }

    /// <summary>Gets or sets the intercompany receivable account.</summary>
    public Guid? IcReceivableAccountId { get; set; }

    /// <summary>Gets or sets the intercompany payable account.</summary>
    public Guid? IcPayableAccountId { get; set; }

    /// <summary>Gets or sets the intercompany revenue account.</summary>
    public Guid? IcRevenueAccountId { get; set; }

    /// <summary>Gets or sets the intercompany expense account.</summary>
    public Guid? IcExpenseAccountId { get; set; }

    /// <summary>Gets or sets the output VAT account.</summary>
    public Guid? VatPayableAccountId { get; set; }

    /// <summary>Gets or sets the input VAT account.</summary>
    public Guid? VatReceivableAccountId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

// <copyright file="ExpensePolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>An expense policy of a jurisdiction; a row without tenant is shared and a row of the company takes precedence.</summary>
public sealed class ExpensePolicy : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction (see <see cref="ExpenseJurisdictions"/>).</summary>
    public string Jurisdiction { get; set; } = ExpenseJurisdictions.Italy;

    /// <summary>Gets or sets a value indicating whether the policy applies.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether duplicate lines are reported.</summary>
    public bool DuplicateDetection { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a payment that cannot be traced blocks the submission.</summary>
    public bool BlockNonTraceable { get; set; }

    /// <summary>Gets or sets the amount up to which no receipt is needed.</summary>
    public decimal ReceiptThreshold { get; set; }

    /// <summary>Gets or sets the reimbursement per kilometre.</summary>
    public decimal? MileageRatePerKm { get; set; }

    /// <summary>Gets or sets the daily limit of the per-diem allowance.</summary>
    public decimal? PerDiemDailyLimit { get; set; }

    /// <summary>Gets or sets the days after which an expense is reported as too old.</summary>
    public int? MaxAgeDays { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

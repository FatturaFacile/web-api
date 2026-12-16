// <copyright file="CreditInsurancePolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>
/// A credit insurance policy: the insurer covers a percentage of the insured receivables of the customers it grants a cover
/// for, up to the total cover of the policy; the Laravel table "credit_insurance_policies".
/// </summary>
public sealed class CreditInsurancePolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the insurer.</summary>
    public string Insurer { get; set; } = string.Empty;

    /// <summary>Gets or sets the policy number.</summary>
    public string PolicyNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of the policy.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last day of the policy.</summary>
    public DateOnly EndsOn { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the percentage of a loss the insurer pays.</summary>
    public decimal CoveragePercentage { get; set; }

    /// <summary>Gets or sets the most the covers granted under the policy can add up to; none means no ceiling.</summary>
    public decimal? MaxTotalCover { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="CreditInsurancePolicyStatuses"/>.</summary>
    public string Status { get; set; } = CreditInsurancePolicyStatuses.Active;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Tells whether the policy is in force on a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the policy is active and the day falls in its period.</returns>
    public bool IsInForceOn(DateOnly day) =>
        string.Equals(Status, CreditInsurancePolicyStatuses.Active, StringComparison.Ordinal) && StartsOn <= day && EndsOn >= day;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

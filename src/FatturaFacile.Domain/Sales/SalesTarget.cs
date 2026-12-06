// <copyright file="SalesTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A sales target (table "sales_targets"): the net sales expected of a sales representative or of a team in a period.
/// </summary>
public sealed class SalesTarget : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SalesTarget"/> class.
    /// </summary>
    /// <param name="salesRepresentativeId">The representative the target is set for, or <see langword="null"/> for a team target.</param>
    /// <param name="salesTeamId">The team the target is set for, or <see langword="null"/> for a representative target.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    /// <param name="targetAmount">The net sales expected.</param>
    /// <param name="currency">The ISO 4217 currency code.</param>
    /// <exception cref="ArgumentException">Both owners or neither is given, or the currency is not a three-letter code.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The period is reversed or the amount is not greater than zero.</exception>
    public SalesTarget(Guid? salesRepresentativeId, Guid? salesTeamId, DateOnly periodStart, DateOnly periodEnd, decimal targetAmount, string currency)
    {
        if ((salesRepresentativeId is null) == (salesTeamId is null))
        {
            throw new ArgumentException("A target belongs to a sales representative or to a team.", nameof(salesRepresentativeId));
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(periodEnd, periodStart);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(targetAmount, 0m);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim();
        if (trimmed.Length != 3)
        {
            throw new ArgumentException("The currency must be a three-letter ISO 4217 code.", nameof(currency));
        }

        SalesRepresentativeId = salesRepresentativeId;
        SalesTeamId = salesTeamId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        TargetAmount = targetAmount;
        Currency = trimmed.ToUpperInvariant();
    }

    private SalesTarget()
    {
        Currency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the representative the target is set for.
    /// </summary>
    public Guid? SalesRepresentativeId { get; }

    /// <summary>
    /// Gets the team the target is set for.
    /// </summary>
    public Guid? SalesTeamId { get; }

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly PeriodStart { get; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodEnd { get; }

    /// <summary>
    /// Gets the net sales expected.
    /// </summary>
    public decimal TargetAmount { get; }

    /// <summary>
    /// Gets the ISO 4217 currency code of the target.
    /// </summary>
    public string Currency { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

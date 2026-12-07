// <copyright file="IntragroupDividend.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A dividend paid inside a consolidation group (Laravel "IntragroupDividend", table "gl_intragroup_dividends"): the payer reduces its
/// equity and the receiver books income that the consolidation eliminates.
/// </summary>
/// <param name="groupId">The group.</param>
/// <param name="payerTenantId">The member that pays.</param>
/// <param name="receiverTenantId">The member that receives, another member than the payer.</param>
/// <param name="dividendDate">The date of the dividend.</param>
/// <param name="amount">The amount in the group currency, above 0.</param>
/// <param name="incomeAccountId">The dividend income account of the receiver.</param>
/// <param name="equityAccountId">The equity account of the payer that carries the dividend.</param>
public sealed class IntragroupDividend(Guid groupId, Guid payerTenantId, Guid receiverTenantId, DateOnly dividendDate, decimal amount, Guid incomeAccountId, Guid equityAccountId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The number of decimals of the amount.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public Guid GroupId { get; } = groupId;

    /// <summary>
    /// Gets the member that pays.
    /// </summary>
    public Guid PayerTenantId { get; } = payerTenantId;

    /// <summary>
    /// Gets the member that receives.
    /// </summary>
    public Guid ReceiverTenantId { get; } = receiverTenantId != payerTenantId
        ? receiverTenantId
        : throw new ArgumentException("A dividend is paid to another company.", nameof(receiverTenantId));

    /// <summary>
    /// Gets the date of the dividend.
    /// </summary>
    public DateOnly DividendDate { get; } = dividendDate;

    /// <summary>
    /// Gets the amount.
    /// </summary>
    public decimal Amount { get; } = amount > 0
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount is above 0.");

    /// <summary>
    /// Gets the dividend income account of the receiver.
    /// </summary>
    public Guid IncomeAccountId { get; } = incomeAccountId;

    /// <summary>
    /// Gets the equity account of the payer.
    /// </summary>
    public Guid EquityAccountId { get; } = equityAccountId;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

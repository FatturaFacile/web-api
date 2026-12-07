// <copyright file="ConsolidationRunBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The balance of one account of one member in a consolidation run (Laravel "ConsolidationRunBalance", table
/// "gl_consolidation_run_balances"): the local balance, the rate and the balance in the group currency. Amounts are debit less credit.
/// </summary>
/// <param name="runId">The run.</param>
/// <param name="memberTenantId">The member.</param>
/// <param name="accountId">The account of the member.</param>
/// <param name="accountCode">The code the account has in the group chart.</param>
/// <param name="accountName">The name the account has in the group chart.</param>
/// <param name="accountType">The account type.</param>
/// <param name="consolidationMethod">The consolidation method of the member.</param>
/// <param name="ownershipPercentage">The share of the group in the member, in percent.</param>
/// <param name="localCurrency">The currency of the member.</param>
/// <param name="localNet">The balance in the currency of the member.</param>
/// <param name="rateBasis">The rate basis, see <see cref="ConsolidationVocabulary.RateClosing"/>.</param>
/// <param name="rate">The rate into the group currency.</param>
/// <param name="groupNet">The balance in the group currency.</param>
/// <param name="consolidatedShare">The share of the balance that is consolidated, in percent.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the Laravel table are the constructor arguments of the entity.")]
public sealed class ConsolidationRunBalance(
    Guid runId,
    Guid memberTenantId,
    Guid? accountId,
    string accountCode,
    string accountName,
    string accountType,
    string consolidationMethod,
    decimal ownershipPercentage,
    string localCurrency,
    decimal localNet,
    string rateBasis,
    decimal rate,
    decimal groupNet,
    decimal consolidatedShare) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The number of decimals of the amounts.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <summary>
    /// The number of decimals of the rate.
    /// </summary>
    public const int RateDecimals = 6;

    private static readonly string[] DebitTypes = [LedgerAccountTypes.Asset, LedgerAccountTypes.Wip, LedgerAccountTypes.Expense, LedgerAccountTypes.Cogs];

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the run.
    /// </summary>
    public Guid RunId { get; } = runId;

    /// <summary>
    /// Gets the member.
    /// </summary>
    public Guid MemberTenantId { get; } = memberTenantId;

    /// <summary>
    /// Gets the account of the member.
    /// </summary>
    public Guid? AccountId { get; } = accountId;

    /// <summary>
    /// Gets the code of the account in the group chart.
    /// </summary>
    public string AccountCode { get; } = accountCode;

    /// <summary>
    /// Gets the name of the account in the group chart.
    /// </summary>
    public string AccountName { get; } = accountName;

    /// <summary>
    /// Gets the account type.
    /// </summary>
    public string AccountType { get; } = accountType;

    /// <summary>
    /// Gets the side the account normally carries: "debit" or "credit".
    /// </summary>
    public string NormalBalance { get; } = DebitTypes.Contains(accountType, StringComparer.Ordinal) ? "debit" : "credit";

    /// <summary>
    /// Gets the consolidation method of the member.
    /// </summary>
    public string ConsolidationMethod { get; } = ConsolidationVocabulary.Require(ConsolidationVocabulary.ConsolidationMethods, consolidationMethod, nameof(consolidationMethod));

    /// <summary>
    /// Gets the share of the group in the member, in percent.
    /// </summary>
    public decimal OwnershipPercentage { get; } = ownershipPercentage;

    /// <summary>
    /// Gets the currency of the member.
    /// </summary>
    public string LocalCurrency { get; } = localCurrency;

    /// <summary>
    /// Gets the balance in the currency of the member (debit less credit).
    /// </summary>
    public decimal LocalNet { get; } = localNet;

    /// <summary>
    /// Gets the rate basis.
    /// </summary>
    public string RateBasis { get; } = rateBasis;

    /// <summary>
    /// Gets the rate into the group currency.
    /// </summary>
    public decimal Rate { get; } = rate;

    /// <summary>
    /// Gets the balance in the group currency (debit less credit).
    /// </summary>
    public decimal GroupNet { get; } = groupNet;

    /// <summary>
    /// Gets the share of the balance that is consolidated, in percent.
    /// </summary>
    public decimal ConsolidatedShare { get; } = consolidatedShare;

    /// <summary>
    /// Gets the balance that goes into the consolidated figures: the group balance times the consolidated share.
    /// </summary>
    public decimal Contribution => decimal.Round(GroupNet * ConsolidatedShare / 100m, AmountDecimals, MidpointRounding.AwayFromZero);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

// <copyright file="LedgerSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The ledger policy of a tenant (table "gl_ledger_settings", Laravel "LedgerSetting"): the four-eyes approval of manual
/// journals and the treatment of unrealised exchange gains. One row per tenant.
/// </summary>
public sealed class LedgerSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The highest approval threshold the column holds (Laravel "max:99999999999").
    /// </summary>
    public const decimal MaxThreshold = 99_999_999_999m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a manual journal needs the approval of a second person.
    /// </summary>
    public bool ManualJournalApprovalRequired { get; private set; }

    /// <summary>
    /// Gets the journal total from which the approval is required, or <see langword="null"/> for every journal.
    /// </summary>
    public decimal? ManualJournalApprovalThreshold { get; private set; }

    /// <summary>
    /// Gets the provision account of the unrealised exchange gains.
    /// </summary>
    public Guid? FxUnrealisedGainProvisionAccountId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the Swiss imparity principle is enforced.
    /// </summary>
    public bool EnforceSwissImparityPrinciple { get; private set; } = true;

    /// <summary>
    /// Gets the chosen treatment of the unrealised gains, or <see langword="null"/> for the default of the country.
    /// </summary>
    public string? UnrealisedGainTreatment { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the four-eyes approval flag.
    /// </summary>
    /// <param name="required">Whether a second approval is required.</param>
    public void SetApprovalRequired(bool required) => ManualJournalApprovalRequired = required;

    /// <summary>
    /// Sets the approval threshold, rounded to four decimals.
    /// </summary>
    /// <param name="threshold">The threshold, or <see langword="null"/> to approve every journal.</param>
    /// <exception cref="ArgumentOutOfRangeException">The threshold is negative or above <see cref="MaxThreshold"/>.</exception>
    public void SetApprovalThreshold(decimal? threshold)
    {
        if (threshold is < 0 or > MaxThreshold)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), threshold, "The threshold must be between 0 and 99999999999.");
        }

        ManualJournalApprovalThreshold = threshold is null ? null : Math.Round(threshold.Value, 4, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Sets the provision account of the unrealised exchange gains.
    /// </summary>
    /// <param name="accountId">The account, or <see langword="null"/> to clear it.</param>
    public void SetFxProvisionAccount(Guid? accountId) => FxUnrealisedGainProvisionAccountId = accountId;

    /// <summary>
    /// Sets whether the Swiss imparity principle is enforced.
    /// </summary>
    /// <param name="enforce">Whether it is enforced.</param>
    public void SetEnforceImparity(bool enforce) => EnforceSwissImparityPrinciple = enforce;

    /// <summary>
    /// Sets the treatment of the unrealised gains.
    /// </summary>
    /// <param name="treatment">The treatment, or <see langword="null"/> for the default of the country.</param>
    /// <exception cref="ArgumentException">The treatment does not exist.</exception>
    public void SetGainTreatment(string? treatment) =>
        UnrealisedGainTreatment = treatment is null || UnrealisedGainTreatments.IsValid(treatment)
            ? treatment
            : throw new ArgumentException("The unrealised gain treatment does not exist.", nameof(treatment));

    /// <summary>
    /// Determines whether a manual journal of a total needs a second approval.
    /// </summary>
    /// <param name="total">The journal total.</param>
    /// <returns><see langword="true"/> when the approval is required and the total reaches the threshold.</returns>
    public bool RequiresApprovalFor(decimal total) =>
        ManualJournalApprovalRequired && (ManualJournalApprovalThreshold is null || total >= ManualJournalApprovalThreshold);
}

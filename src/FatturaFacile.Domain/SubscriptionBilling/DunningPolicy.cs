// <copyright file="DunningPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The dunning policy of the company (table "sub_dunning_policies"): the days of delay at which an unpaid subscription invoice
/// escalates from a soft reminder to a formal notice, a suspension and a termination, and how often a collection is retried.
/// </summary>
public sealed class DunningPolicy : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest policy name.</summary>
    public const int NameMaxLength = 100;

    /// <summary>The default days of delay of the soft reminder.</summary>
    public const int DefaultSoftReminderDays = 3;

    /// <summary>The default days of delay of the formal notice.</summary>
    public const int DefaultFormalNoticeDays = 10;

    /// <summary>The default days of delay of the suspension.</summary>
    public const int DefaultSuspensionDays = 25;

    /// <summary>The default days of delay of the termination.</summary>
    public const int DefaultTerminationDays = 45;

    /// <summary>The default number of collection retries.</summary>
    public const int DefaultMaxCollectionRetries = 3;

    /// <summary>The default days between two collection retries.</summary>
    public const int DefaultRetryIntervalDays = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="DunningPolicy"/> class, the default policy with the default days.
    /// </summary>
    public DunningPolicy()
    {
        PolicyName = "Default";
        IsDefault = true;
        SoftReminderDays = DefaultSoftReminderDays;
        FormalNoticeDays = DefaultFormalNoticeDays;
        SuspensionDays = DefaultSuspensionDays;
        TerminationDays = DefaultTerminationDays;
        MaxCollectionRetries = DefaultMaxCollectionRetries;
        RetryIntervalDays = DefaultRetryIntervalDays;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the name.</summary>
    public string PolicyName { get; private set; }

    /// <summary>Gets a value indicating whether this is the policy the company uses.</summary>
    public bool IsDefault { get; private set; }

    /// <summary>Gets the days of delay of the soft reminder.</summary>
    public int SoftReminderDays { get; private set; }

    /// <summary>Gets the days of delay of the formal notice.</summary>
    public int FormalNoticeDays { get; private set; }

    /// <summary>Gets the days of delay of the suspension.</summary>
    public int SuspensionDays { get; private set; }

    /// <summary>Gets the days of delay of the termination.</summary>
    public int TerminationDays { get; private set; }

    /// <summary>Gets the number of collection retries.</summary>
    public int MaxCollectionRetries { get; private set; }

    /// <summary>Gets the days between two collection retries.</summary>
    public int RetryIntervalDays { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Saves the policy as the default one of the company.</summary>
    /// <param name="policyName">The name.</param>
    /// <param name="softReminderDays">The days of delay of the soft reminder.</param>
    /// <param name="formalNoticeDays">The days of delay of the formal notice, above the soft reminder.</param>
    /// <param name="suspensionDays">The days of delay of the suspension, above the formal notice.</param>
    /// <param name="terminationDays">The days of delay of the termination, above the suspension.</param>
    /// <param name="maxCollectionRetries">The number of collection retries, or <see langword="null"/> to keep the current one.</param>
    /// <param name="retryIntervalDays">The days between two retries, or <see langword="null"/> to keep the current one.</param>
    public void Save(string policyName, int softReminderDays, int formalNoticeDays, int suspensionDays, int terminationDays, int? maxCollectionRetries, int? retryIntervalDays)
    {
        PolicyName = CatalogText.Required(policyName, NameMaxLength, nameof(policyName));
        IsDefault = true;
        SoftReminderDays = softReminderDays;
        FormalNoticeDays = formalNoticeDays;
        SuspensionDays = suspensionDays;
        TerminationDays = terminationDays;
        MaxCollectionRetries = maxCollectionRetries ?? MaxCollectionRetries;
        RetryIntervalDays = retryIntervalDays ?? RetryIntervalDays;
    }
}

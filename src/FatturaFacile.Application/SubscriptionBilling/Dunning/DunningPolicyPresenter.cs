// <copyright file="DunningPolicyPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Presents the dunning policy of the company.
/// </summary>
public static class DunningPolicyPresenter
{
    /// <summary>Presents a saved policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The policy as the API shows it.</returns>
    public static DunningPolicyDto Present(DunningPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new DunningPolicyDto(
            policy.Id,
            policy.PolicyName,
            policy.IsDefault,
            policy.SoftReminderDays,
            policy.FormalNoticeDays,
            policy.SuspensionDays,
            policy.TerminationDays,
            policy.MaxCollectionRetries,
            policy.RetryIntervalDays,
            policy.CreatedAt);
    }

    /// <summary>Presents the built-in policy a company uses until it saves its own.</summary>
    /// <returns>The built-in policy, without an identifier.</returns>
    public static DunningPolicyDto Builtin() => Present(new DunningPolicy()) with { Id = null, IsDefault = false };
}

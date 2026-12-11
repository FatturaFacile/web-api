// <copyright file="DunningPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The dunning policy of the company.
/// </summary>
/// <param name="Id">The policy; none while the company still uses the defaults.</param>
/// <param name="PolicyName">The name.</param>
/// <param name="IsDefault">Whether it is the policy the company uses.</param>
/// <param name="SoftReminderDays">The days of delay of the soft reminder.</param>
/// <param name="FormalNoticeDays">The days of delay of the formal notice.</param>
/// <param name="SuspensionDays">The days of delay of the suspension.</param>
/// <param name="TerminationDays">The days of delay of the termination.</param>
/// <param name="MaxCollectionRetries">The number of collection retries.</param>
/// <param name="RetryIntervalDays">The days between two retries.</param>
/// <param name="CreatedAt">When the policy was created.</param>
public sealed record DunningPolicyDto(
    Guid? Id,
    string PolicyName,
    bool IsDefault,
    int SoftReminderDays,
    int FormalNoticeDays,
    int SuspensionDays,
    int TerminationDays,
    int MaxCollectionRetries,
    int RetryIntervalDays,
    DateTime? CreatedAt);

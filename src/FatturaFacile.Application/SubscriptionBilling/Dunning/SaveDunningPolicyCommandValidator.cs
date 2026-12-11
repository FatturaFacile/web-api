// <copyright file="SaveDunningPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Validates <see cref="SaveDunningPolicyCommand"/>, worded like the Laravel "DunningPolicyRequest".
/// </summary>
public sealed class SaveDunningPolicyCommandValidator : AbstractValidator<SaveDunningPolicyCommand>
{
    private const int MaxSoftReminderDays = 365;

    private const int MaxSuspensionDays = 730;

    private const int MaxTerminationDays = 1095;

    private const int MaxRetries = 10;

    private const int MaxRetryIntervalDays = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDunningPolicyCommandValidator"/> class.
    /// </summary>
    public SaveDunningPolicyCommandValidator()
    {
        this.Check(CheckFields);
    }

    private static void CheckFields(SaveDunningPolicyCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.Text(failures, "policy_name", command.PolicyName, Presence.Required, DunningPolicy.NameMaxLength);
        ClmValidation.Whole(failures, "soft_reminder_days", command.SoftReminderDays, Presence.Required, 0, MaxSoftReminderDays);
        CheckGreater(failures, "formal_notice_days", command.FormalNoticeDays, "soft_reminder_days", command.SoftReminderDays, MaxSoftReminderDays);
        CheckGreater(failures, "suspension_days", command.SuspensionDays, "formal_notice_days", command.FormalNoticeDays, MaxSuspensionDays);
        CheckGreater(failures, "termination_days", command.TerminationDays, "suspension_days", command.SuspensionDays, MaxTerminationDays);
        ClmValidation.Whole(failures, "max_collection_retries", command.MaxCollectionRetries, Presence.Optional, 0, MaxRetries);
        ClmValidation.Whole(failures, "retry_interval_days", command.RetryIntervalDays, Presence.Optional, 1, MaxRetryIntervalDays);
    }

    private static void CheckGreater(ICollection<ValidationFailure> failures, string field, Optional<int?> value, string lowerField, Optional<int?> lower, int max)
    {
        if (!ContractRules.Filled(failures, field, value, Presence.Required))
        {
            return;
        }

        if (lower.Value is { } floor && value.Value!.Value <= floor)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be greater than {ContractRules.Label(lowerField)}.");
        }
        else if (value.Value!.Value > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}

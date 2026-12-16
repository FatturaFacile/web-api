// <copyright file="PolicyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation.Results;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>The rules of a dunning policy and its levels (Laravel "PolicyRequest").</summary>
public static class PolicyRules
{
    private const int MaxLevels = 4;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IPolicyBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, 150);
        ContractRules.OneOf(failures, "jurisdiction", body.Jurisdiction, Presence.Required, DebtJurisdictions.All);
        ClmValidation.ExactLength(failures, "currency", body.Currency, Presence.Optional, 3);
        ContractRules.Amount(failures, "min_overdue_amount", body.MinOverdueAmount, Presence.Optional, min: 0m, max: null);
        ContractRules.OneOf(failures, "interest_basis", body.InterestBasis, Presence.Optional, InterestBases.All);
        ContractRules.Amount(failures, "contractual_rate_percent", body.ContractualRatePercent, Presence.Optional, 0m, 100m);
        CheckLevels(failures, body.Levels);
    }

    /// <summary>Copies the sent fields to a policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(DunningPolicy policy, IPolicyBody body)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(body);
        policy.Name = body.Name.Value ?? policy.Name;
        policy.Jurisdiction = body.Jurisdiction.Value ?? policy.Jurisdiction;
        policy.Currency = body.Currency.Value?.ToUpperInvariant();
        policy.CustomerId = body.CustomerId.Value;
        policy.IsDefault = body.IsDefault.Value ?? false;
        policy.IsActive = body.IsActive.Value ?? true;
        policy.MinOverdueAmount = body.MinOverdueAmount.Value ?? 0m;
        policy.InterestBasis = body.InterestBasis.Value ?? InterestBases.Actual365;
        policy.ContractualRatePercent = body.ContractualRatePercent.Value;
    }

    /// <summary>Copies the sent fields to a level.</summary>
    /// <param name="level">The level.</param>
    /// <param name="input">The fields.</param>
    public static void Apply(DunningPolicyLevel level, PolicyLevelInput input)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(input);
        level.Level = input.Level.Value ?? level.Level;
        level.MinDaysOverdue = input.MinDaysOverdue.Value ?? level.MinDaysOverdue;
        level.WaitDays = input.WaitDays.Value ?? 0;
        level.DeadlineDays = input.DeadlineDays.Value ?? 10;
        level.FeeAmount = input.FeeAmount.Value ?? 0m;
        level.ChargeInterest = input.ChargeInterest.Value ?? false;
        level.Channels = DunningChannels.Join(input.Channels.Value);
        level.LegalWarning = input.LegalWarning.Value ?? false;
        level.IsActive = input.IsActive.Value ?? true;
    }

    private static void CheckLevels(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<PolicyLevelInput>?> levels)
    {
        if (levels.Value is not { } list)
        {
            ContractRules.Add(failures, "levels", "The levels field is required.");
            return;
        }

        if (list.Count == 0)
        {
            ContractRules.Add(failures, "levels", "The levels field must have at least 1 items.");
            return;
        }

        if (list.Count > MaxLevels)
        {
            ContractRules.Add(failures, "levels", "The levels field must not have more than 4 items.");
        }

        var seen = new HashSet<int>();
        for (var index = 0; index < list.Count; index++)
        {
            var prefix = "levels." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var level = list[index];
            ClmValidation.Whole(failures, prefix + "level", level.Level, Presence.Required, 0, 3);
            if (level.Level.Value is { } number && !seen.Add(number))
            {
                ContractRules.Add(failures, prefix + "level", "The " + ContractRules.Label(prefix + "level") + " field has a duplicate value.");
            }

            ClmValidation.Whole(failures, prefix + "min_days_overdue", level.MinDaysOverdue, Presence.Required, -365, 3650);
            ClmValidation.Whole(failures, prefix + "wait_days", level.WaitDays, Presence.Optional, 0, 365);
            ClmValidation.Whole(failures, prefix + "deadline_days", level.DeadlineDays, Presence.Optional, 0, 365);
            ContractRules.Amount(failures, prefix + "fee_amount", level.FeeAmount, Presence.Optional, min: 0m, max: null);
            CheckChannels(failures, prefix + "channels", level.Channels);
        }
    }

    private static void CheckChannels(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<string>?> channels)
    {
        if (channels.Value is not { } list)
        {
            return;
        }

        for (var index = 0; index < list.Count; index++)
        {
            if (!DunningChannels.All.Contains(list[index], StringComparer.Ordinal))
            {
                var key = field + "." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, key, "The selected " + ContractRules.Label(key) + " is invalid.");
            }
        }
    }
}

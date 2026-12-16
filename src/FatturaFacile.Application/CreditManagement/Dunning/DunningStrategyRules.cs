// <copyright file="DunningStrategyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FluentValidation.Results;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>
/// The rules of a dunning strategy (Laravel "DunningStrategyRequest" and "DunningStrategyService"): the steps are numbered by
/// their position in the payload and their days after the due date never go down, so a case moves through them in order.
/// </summary>
public static class DunningStrategyRules
{
    private const int MaxSteps = 20;
    private const int MaxDays = 3650;
    private const decimal MaxFee = 999_999_999m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">The presence of the mandatory fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IDunningStrategyBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, presence, 120);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 2000);
        CheckSteps(failures, body.Steps, presence);
    }

    /// <summary>Fails when a step is due before the previous one.</summary>
    /// <param name="steps">The steps, in order.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A step has fewer days after the due date than the one before.</exception>
    public static void EnsureOrdered(IReadOnlyList<DunningStepInput> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        var previous = -1;
        for (var index = 0; index < steps.Count; index++)
        {
            var days = steps[index].DaysAfterDue ?? 0;
            if (days < previous)
            {
                throw CreditManagementErrors.StrategyDaysOrder(index);
            }

            previous = days;
        }
    }

    /// <summary>Builds the steps of a strategy, numbered from 1 by their position.</summary>
    /// <param name="strategy">The strategy.</param>
    /// <param name="steps">The steps as sent.</param>
    /// <returns>The new steps.</returns>
    public static IReadOnlyList<CreditDunningStep> BuildSteps(CreditDunningStrategy strategy, IReadOnlyList<DunningStepInput> steps)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        ArgumentNullException.ThrowIfNull(steps);
        var built = new List<CreditDunningStep>(steps.Count);
        for (var index = 0; index < steps.Count; index++)
        {
            var step = steps[index];
            built.Add(new CreditDunningStep
            {
                StrategyId = strategy.Id,
                StepOrder = index + 1,
                Name = step.Name ?? string.Empty,
                DaysAfterDue = step.DaysAfterDue ?? 0,
                Channel = step.Channel ?? CreditDunningChannels.Email,
                TemplateKey = step.TemplateKey,
                FeeAmount = ReceivablesMath.Round(step.FeeAmount ?? 0m),
                Escalates = step.Escalates ?? false,
            });
        }

        return built;
    }

    private static void CheckSteps(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<DunningStepInput>?> steps, Presence presence)
    {
        if (!steps.HasValue || steps.Value is null)
        {
            if (presence == Presence.Required || (presence == Presence.RequiredWhenSent && steps.HasValue))
            {
                ContractRules.Add(failures, "steps", "The steps field is required.");
            }

            return;
        }

        if (steps.Value.Count < 1)
        {
            ContractRules.Add(failures, "steps", "The steps field must have at least 1 items.");
        }
        else if (steps.Value.Count > MaxSteps)
        {
            ContractRules.Add(failures, "steps", $"The steps field must not have more than {MaxSteps.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < steps.Value.Count; index++)
        {
            CheckStep(failures, steps.Value[index], "steps." + index.ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private static void CheckStep(ICollection<ValidationFailure> failures, DunningStepInput step, string prefix)
    {
        ContractRules.Text(failures, prefix + "name", new Optional<string?>(step.Name), Presence.Required, 120);
        var days = prefix + "days_after_due";
        if (ContractRules.Filled(failures, days, new Optional<int?>(step.DaysAfterDue), Presence.Required) && step.DaysAfterDue is { } value && (value < 0 || value > MaxDays))
        {
            ContractRules.Add(failures, days, $"The {ContractRules.Label(days)} field must be between 0 and {MaxDays.ToString(CultureInfo.InvariantCulture)}.");
        }

        ContractRules.OneOf(failures, prefix + "channel", new Optional<string?>(step.Channel), Presence.Required, CreditDunningChannels.All);
        ContractRules.Text(failures, prefix + "template_key", new Optional<string?>(step.TemplateKey), Presence.Optional, 120);
        ContractRules.Amount(failures, prefix + "fee_amount", new Optional<decimal?>(step.FeeAmount), Presence.Optional, 0m, MaxFee);
    }
}

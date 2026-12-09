// <copyright file="RuleFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AgentCommissions;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// The rules shared by the commands that write commission rules.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class RuleFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : RuleFields
{
    private const decimal PercentMax = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RuleFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the name and the kind must be present.</param>
    protected RuleFieldsValidator(bool isCreate)
    {
        RequiredText(c => c.Name, "name", CommissionRule.NameMaxLength, c => isCreate || c.Name.HasValue);
        RequiredChoice(c => c.RateType, "rate_type", RateTypes.All, _ => isCreate);
        Choice(c => c.AccrualBasis, "accrual_basis", AccrualBases.All);
        _ = RuleFor(c => c.Rate.Value)
            .Must(value => value is null or (>= 0m and <= PercentMax))
            .WithMessage("The rate field must be between 0 and 100.")
            .When(c => c.Rate.HasValue)
            .OverridePropertyName("rate");
        AtLeast(c => c.FixedAmount, "fixed_amount", 0m);
        _ = RuleFor(c => c.Priority.Value)
            .Must(value => value is >= 1 and <= CommissionRule.MaxPriority)
            .WithMessage($"The priority field must be between 1 and {CommissionRule.MaxPriority.ToString(CultureInfo.InvariantCulture)}.")
            .When(c => c.Priority.HasValue)
            .OverridePropertyName("priority");
        _ = RuleFor(c => c.IsActive.Value)
            .NotNull()
            .WithMessage("The is active field must be true or false.")
            .When(c => c.IsActive.HasValue)
            .OverridePropertyName("is_active");
        _ = RuleFor(c => c.ValidTo.Value)
            .Must((command, to) => to is null || command.ValidFrom.Value is not { } from || to.Value >= from)
            .WithMessage("The valid to field must be a date after or equal to valid from.")
            .OverridePropertyName("valid_to");
        _ = RuleFor(c => c).Custom(CheckTiers);
    }

    private static void CheckTiers(TCommand command, ValidationContext<TCommand> context)
    {
        var tiers = command.Tiers.Value;
        if (tiers is null)
        {
            return;
        }

        if (tiers.Count > CommissionRule.MaxTiers)
        {
            context.AddFailure("tiers", $"The tiers field must not have more than {CommissionRule.MaxTiers.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < tiers.Count; index++)
        {
            var tier = tiers[index];
            var prefix = $"tiers.{index.ToString(CultureInfo.InvariantCulture)}";
            if (tier.ThresholdFrom is not { } from)
            {
                context.AddFailure($"{prefix}.threshold_from", $"The {prefix}.threshold_from field is required.");
            }
            else if (from < 0m)
            {
                context.AddFailure($"{prefix}.threshold_from", $"The {prefix}.threshold_from field must be at least 0.");
            }

            if (tier.ThresholdTo is { } to && (tier.ThresholdFrom is not { } start || to <= start))
            {
                context.AddFailure($"{prefix}.threshold_to", $"The {prefix}.threshold_to field must be greater than {prefix}.threshold_from.");
            }

            if (tier.Rate is not { } rate)
            {
                context.AddFailure($"{prefix}.rate", $"The {prefix}.rate field is required.");
            }
            else if (rate is < 0m or > PercentMax)
            {
                context.AddFailure($"{prefix}.rate", $"The {prefix}.rate field must be between 0 and 100.");
            }
        }
    }
}

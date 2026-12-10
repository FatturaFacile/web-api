// <copyright file="SavePromotionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Validates <see cref="SavePromotionCommand"/> (Laravel "PromotionRequest": a PUT validates the code, the name, the type and the
/// rules only when it sends them).
/// </summary>
public sealed class SavePromotionCommandValidator : AbstractValidator<SavePromotionCommand>
{
    private readonly IRepository<Promotion> _promotions;
    private readonly PromotionRulesChecker _rules;

    /// <summary>
    /// Initializes a new instance of the <see cref="SavePromotionCommandValidator"/> class.
    /// </summary>
    /// <param name="promotions">The promotions.</param>
    /// <param name="rules">The rules checker.</param>
    public SavePromotionCommandValidator(IRepository<Promotion> promotions, PromotionRulesChecker rules)
    {
        _promotions = promotions;
        _rules = rules;
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            await CheckAsync(failures, command, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void CheckFlags(List<ValidationFailure> failures, SavePromotionCommand command)
    {
        if (command.IsStackable.HasValue && command.IsStackable.Value is null)
        {
            ContractRules.Add(failures, "is_stackable", "The is stackable field must be true or false.");
        }

        if (command.IsActive.HasValue && command.IsActive.Value is null)
        {
            ContractRules.Add(failures, "is_active", "The is active field must be true or false.");
        }
    }

    private async Task CheckAsync(List<ValidationFailure> failures, SavePromotionCommand command, CancellationToken cancellationToken)
    {
        var presence = command.Id is null ? Presence.Required : Presence.RequiredWhenSent;
        var known = failures.Count;
        ContractRules.Text(failures, "code", command.Code, presence, Promotion.CodeMaxLength);
        if (failures.Count == known && command.Code.Value is { } code)
        {
            var ignore = command.Id;
            if (await _promotions.AnyAsync(p => p.Code == code && p.Id != ignore, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "code", "The code has already been taken.");
            }
        }

        ContractRules.Text(failures, "name", command.Name, presence, Promotion.NameMaxLength);
        ContractRules.OneOf(failures, "type", command.Type, presence, PromotionTypes.All);
        if (ContractRules.Filled(failures, "rules", command.Rules, presence))
        {
            await _rules.CheckAsync(failures, command.Rules.Value!.Value, cancellationToken).ConfigureAwait(false);
        }

        PricingRules.Window(failures, command.ValidFrom, command.ValidTo);
        CheckFlags(failures, command);
    }
}

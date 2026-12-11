// <copyright file="SaveToleranceSettingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Validates <see cref="SaveToleranceSettingCommand"/> (Laravel "SaveToleranceSettingRequest").
/// </summary>
public sealed class SaveToleranceSettingCommandValidator : AbstractValidator<SaveToleranceSettingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveToleranceSettingCommandValidator"/> class.
    /// </summary>
    public SaveToleranceSettingCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, SaveToleranceSettingCommand command)
    {
        var known = failures.Count;
        ContractRules.OneOf(failures, "scope_type", command.ScopeType, Presence.Required, DeliveryToleranceScopes.All);
        if (failures.Count == known && !string.Equals(command.ScopeType.Value, DeliveryToleranceScopes.Tenant, StringComparison.Ordinal))
        {
            _ = ContractRules.Filled(failures, "scope_id", command.ScopeId, Presence.Required);
        }

        ContractRules.Amount(failures, "over_delivery_tolerance_pct", command.OverDeliveryTolerancePct, Presence.Required, 0m, 100m);
        ContractRules.Amount(failures, "under_delivery_tolerance_pct", command.UnderDeliveryTolerancePct, Presence.Required, 0m, 100m);
        ContractRules.OneOf(failures, "enforcement_mode", command.EnforcementMode, Presence.Required, EnforcementModes.All);
    }
}

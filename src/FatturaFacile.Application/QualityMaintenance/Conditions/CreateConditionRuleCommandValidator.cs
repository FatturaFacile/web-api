// <copyright file="CreateConditionRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Validates <see cref="CreateConditionRuleCommand"/>.</summary>
public sealed class CreateConditionRuleCommandValidator : AbstractValidator<CreateConditionRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateConditionRuleCommandValidator"/> class.</summary>
    public CreateConditionRuleCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ConditionRuleChecks.Check(failures, command, creating: true);
            _ = ContractRules.Filled(failures, "asset_id", command.AssetId, Presence.Required);
        });
    }
}

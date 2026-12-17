// <copyright file="UpdateConditionRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Validates <see cref="UpdateConditionRuleCommand"/>.</summary>
public sealed class UpdateConditionRuleCommandValidator : AbstractValidator<UpdateConditionRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateConditionRuleCommandValidator"/> class.</summary>
    public UpdateConditionRuleCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ConditionRuleChecks.Check(failures, command, creating: false);
            if (command.AssetId.HasValue)
            {
                ContractRules.Add(failures, "asset_id", "The asset id field is prohibited.");
            }
        });
    }
}

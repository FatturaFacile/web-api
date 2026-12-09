// <copyright file="UpdateRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Validates the change of a commission rule.
/// </summary>
public sealed class UpdateRuleCommandValidator : RuleFieldsValidator<UpdateRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRuleCommandValidator"/> class.
    /// </summary>
    public UpdateRuleCommandValidator()
        : base(isCreate: false)
    {
    }
}

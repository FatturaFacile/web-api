// <copyright file="CreateRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Validates a new commission rule.
/// </summary>
public sealed class CreateRuleCommandValidator : RuleFieldsValidator<CreateRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRuleCommandValidator"/> class.
    /// </summary>
    public CreateRuleCommandValidator()
        : base(isCreate: true)
    {
    }
}

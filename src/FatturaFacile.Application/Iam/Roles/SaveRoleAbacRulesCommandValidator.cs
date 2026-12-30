// <copyright file="SaveRoleAbacRulesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Validates <see cref="SaveRoleAbacRulesCommand"/>.</summary>
public sealed class SaveRoleAbacRulesCommandValidator : AbstractValidator<SaveRoleAbacRulesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveRoleAbacRulesCommandValidator"/> class.
    /// </summary>
    public SaveRoleAbacRulesCommandValidator()
    {
        _ = RuleFor(c => c.Input.Rules).NotNull().OverridePropertyName("rules");
        _ = RuleForEach(c => c.Input.Rules).Must(IsValid).WithMessage("Give a permission, the effect allow or deny and at least one supported condition.").OverridePropertyName("rules");
    }

    private static bool IsValid(RoleAbacRuleDto rule) =>
        rule is { Permission.Length: > 0 and <= 120, Conditions.Count: > 0 }
        && (string.Equals(rule.Effect, AbacVocabulary.Allow, StringComparison.Ordinal) || string.Equals(rule.Effect, AbacVocabulary.Deny, StringComparison.Ordinal))
        && rule.Conditions.All(c => c is not null
            && AbacVocabulary.Attributes.Contains(c.Attribute, StringComparer.Ordinal)
            && AbacVocabulary.Operators.Contains(c.Operator, StringComparer.Ordinal)
            && c.Value.ValueKind != JsonValueKind.Undefined);
}

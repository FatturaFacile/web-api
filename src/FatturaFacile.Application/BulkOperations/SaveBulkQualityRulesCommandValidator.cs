// <copyright file="SaveBulkQualityRulesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="SaveBulkQualityRulesCommand"/>.</summary>
public sealed class SaveBulkQualityRulesCommandValidator : AbstractValidator<SaveBulkQualityRulesCommand>
{
    private static readonly string[] Types = [BulkQualityRuleSet.Normalization, BulkQualityRuleSet.Integrity, BulkQualityRuleSet.Deduplication];

    private static readonly string[] Severities = [BulkQualityCatalog.Error, BulkQualityCatalog.Warning, BulkQualityRuleSet.Info];

    /// <summary>Initializes a new instance of the <see cref="SaveBulkQualityRulesCommandValidator"/> class.</summary>
    public SaveBulkQualityRulesCommandValidator()
    {
        _ = RuleFor(c => c.Input.EntityType).Must(e => BulkEntityRegistry.Find(e) is not null)
            .WithMessage("The entity is not supported.").OverridePropertyName("entity_type");
        _ = RuleFor(c => c.Input.Rules).Must(v => v is { Count: > 0 and <= 200 })
            .WithMessage("Between 1 and 200 rules are needed.").OverridePropertyName("rules");
        _ = RuleForEach(c => c.Input.Rules).Must(r => r is not null && Types.Contains(r.RuleType, StringComparer.Ordinal))
            .WithMessage("The rule type is not supported.").OverridePropertyName("rules");
        _ = RuleForEach(c => c.Input.Rules).Must(r => r is { IsEnabled: not null, RuleCode.Length: > 0 and <= 60 })
            .WithMessage("A rule needs a code and is_enabled.").OverridePropertyName("rules");
        _ = RuleForEach(c => c.Input.Rules).Must(r => r?.Severity is null || Severities.Contains(r.Severity, StringComparer.Ordinal))
            .WithMessage("The severity is not supported.").OverridePropertyName("rules");
        _ = RuleForEach(c => c.Input.Rules).Must(r => r?.Config is not { } config || config.ValueKind is JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.Null)
            .WithMessage("The settings must be an object.").OverridePropertyName("rules");
    }
}

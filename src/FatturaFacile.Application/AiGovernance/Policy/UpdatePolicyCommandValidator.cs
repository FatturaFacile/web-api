// <copyright file="UpdatePolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// Validates <see cref="UpdatePolicyCommand"/> (Laravel "UpdatePolicyRequest").
/// </summary>
public sealed class UpdatePolicyCommandValidator : AbstractValidator<UpdatePolicyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePolicyCommandValidator"/> class.
    /// </summary>
    public UpdatePolicyCommandValidator()
    {
        _ = RuleFor(c => c.Fields.DefaultRedactionMode.Value)
            .Must(value => value is not null && RedactionModes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected default redaction mode is invalid.")
            .When(c => c.Fields.DefaultRedactionMode.HasValue)
            .OverridePropertyName("default_redaction_mode");
        _ = RuleFor(c => c.Fields.VaultTtlSeconds.Value)
            .Must(value => value is >= TenantAiPolicy.MinVaultTtlSeconds and <= TenantAiPolicy.MaxVaultTtlSeconds)
            .WithMessage($"The vault ttl seconds field must be between {TenantAiPolicy.MinVaultTtlSeconds.ToString(CultureInfo.InvariantCulture)} and {TenantAiPolicy.MaxVaultTtlSeconds.ToString(CultureInfo.InvariantCulture)}.")
            .When(c => c.Fields.VaultTtlSeconds.HasValue)
            .OverridePropertyName("vault_ttl_seconds");
        Flag(c => c.Fields.IsAiEnabled.HasValue, c => c.Fields.IsAiEnabled.Value, "is_ai_enabled");
        Flag(c => c.Fields.RequireHitlForAccounting.HasValue, c => c.Fields.RequireHitlForAccounting.Value, "require_hitl_for_accounting");
        Flag(c => c.Fields.RequireHitlForTax.HasValue, c => c.Fields.RequireHitlForTax.Value, "require_hitl_for_tax");
        Flag(c => c.Fields.RequireHitlForHr.HasValue, c => c.Fields.RequireHitlForHr.Value, "require_hitl_for_hr");
        Flag(c => c.Fields.ZeroDataRetentionEnforced.HasValue, c => c.Fields.ZeroDataRetentionEnforced.Value, "zero_data_retention_enforced");
        _ = RuleFor(c => c.Fields.AllowedRegions).Custom((regions, context) => ValidateRegions(regions.Value, regions.HasValue, context));
        _ = RuleFor(c => c.Fields.PiiEntityRules).Custom((rules, context) => ValidateRules(rules.Value, rules.HasValue, context));
    }

    private static void ValidateRegions(IReadOnlyList<string>? regions, bool sent, ValidationContext<UpdatePolicyCommand> context)
    {
        if (!sent)
        {
            return;
        }

        if (regions is null || regions.Count == 0)
        {
            context.AddFailure("allowed_regions", "The allowed regions field must have at least 1 items.");
            return;
        }

        for (var index = 0; index < regions.Count; index++)
        {
            if (!TenantAiPolicy.Regions.Contains(regions[index], StringComparer.Ordinal))
            {
                var field = "allowed_regions." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(field, $"The selected {field} is invalid.");
            }
        }
    }

    private static void ValidateRules(IReadOnlyDictionary<string, JsonElement>? rules, bool sent, ValidationContext<UpdatePolicyCommand> context)
    {
        if (!sent)
        {
            return;
        }

        if (rules is null)
        {
            context.AddFailure("pii_entity_rules", "The pii entity rules field must be an array.");
            return;
        }

        foreach (var (type, rule) in rules)
        {
            var field = "pii_entity_rules." + type;
            if (!PiiEntityTypes.All.Contains(type, StringComparer.Ordinal))
            {
                context.AddFailure(field, "unknown_entity_type");
            }
            else if (rule.ValueKind != JsonValueKind.Object)
            {
                context.AddFailure(field, $"The {field} field must be an array.");
            }
            else
            {
                ValidateRule(field, rule, context);
            }
        }
    }

    private static void ValidateRule(string field, JsonElement rule, ValidationContext<UpdatePolicyCommand> context)
    {
        if (rule.TryGetProperty("enabled", out var enabled) && enabled.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            context.AddFailure(field + ".enabled", $"The {field}.enabled field must be true or false.");
        }

        if (!rule.TryGetProperty("patterns", out var patterns))
        {
            return;
        }

        if (patterns.ValueKind != JsonValueKind.Array)
        {
            context.AddFailure(field + ".patterns", $"The {field}.patterns field must be an array.");
            return;
        }

        if (patterns.GetArrayLength() > TenantAiPolicy.MaxPatternsPerType)
        {
            context.AddFailure(field + ".patterns", $"The {field}.patterns field must not have more than {TenantAiPolicy.MaxPatternsPerType.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < patterns.GetArrayLength(); index++)
        {
            var pattern = patterns[index];
            var item = $"{field}.patterns.{index.ToString(CultureInfo.InvariantCulture)}";
            if (pattern.ValueKind != JsonValueKind.String)
            {
                context.AddFailure(item, $"The {item} field must be a string.");
            }
            else if (pattern.GetString()!.Length > TenantAiPolicy.PatternMaxLength)
            {
                context.AddFailure(item, $"The {item} field must not be greater than {TenantAiPolicy.PatternMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
            else if (!PiiPatternSyntax.IsValid(pattern.GetString()))
            {
                context.AddFailure(item, "invalid_pattern");
            }
        }
    }

    private void Flag(Func<UpdatePolicyCommand, bool> sent, Func<UpdatePolicyCommand, bool?> value, string field)
    {
        _ = RuleFor(c => value(c))
            .NotNull()
            .WithMessage($"The {field.Replace('_', ' ')} field must be true or false.")
            .When(c => sent(c))
            .OverridePropertyName(field);
    }
}

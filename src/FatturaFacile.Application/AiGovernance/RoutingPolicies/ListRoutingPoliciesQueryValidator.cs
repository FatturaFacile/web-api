// <copyright file="ListRoutingPoliciesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Validates the filters of <see cref="ListRoutingPoliciesQuery"/>: a filter the list cannot read is reported instead of ignored.
/// </summary>
public sealed class ListRoutingPoliciesQueryValidator : AbstractValidator<ListRoutingPoliciesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRoutingPoliciesQueryValidator"/> class.</summary>
    public ListRoutingPoliciesQueryValidator()
    {
        _ = RuleFor(q => q.DataSensitivityClass)
            .Must(value => DataSensitivityClasses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected data sensitivity class is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.DataSensitivityClass))
            .OverridePropertyName("data_sensitivity_class");
        _ = RuleFor(q => q.FeatureModule)
            .Must(value => FeatureCodes.Features.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected feature module is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.FeatureModule))
            .OverridePropertyName("feature_module");
        _ = RuleFor(q => q.IsActive)
            .Must(value => AuditLogFilter.TryParseFlag(value, out _))
            .WithMessage("The is active field must be true or false.")
            .When(q => !string.IsNullOrWhiteSpace(q.IsActive))
            .OverridePropertyName("is_active");
    }
}

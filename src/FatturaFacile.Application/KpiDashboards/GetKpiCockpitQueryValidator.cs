// <copyright file="GetKpiCockpitQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Validates <see cref="GetKpiCockpitQuery"/>.</summary>
public sealed class GetKpiCockpitQueryValidator : AbstractValidator<GetKpiCockpitQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetKpiCockpitQueryValidator"/> class.</summary>
    public GetKpiCockpitQueryValidator()
    {
        _ = RuleFor(q => q.Filter).SetValidator(new KpiFilterInputValidator()).OverridePropertyName(string.Empty);
        _ = RuleFor(q => q.Role).Must(r => r is null || KpiVocabulary.Roles.Contains(r, StringComparer.Ordinal))
            .OverridePropertyName("role").WithMessage("The selected role is invalid.");
        _ = RuleFor(q => q.DashboardId).Must(id => id is null || Guid.TryParse(id, out _))
            .OverridePropertyName("dashboard_id").WithMessage("The dashboard id field must be a valid UUID.");
    }
}

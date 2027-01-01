// <copyright file="SaveCrmRoutingRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="SaveCrmRoutingRuleCommand"/>.</summary>
public sealed class SaveCrmRoutingRuleCommandValidator : AbstractValidator<SaveCrmRoutingRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmRoutingRuleCommandValidator"/> class.</summary>
    public SaveCrmRoutingRuleCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.Priority).InclusiveBetween(0, 100_000).OverridePropertyName("priority");
        _ = RuleFor(c => c.Strategy).Must(v => CrmChoices.Allows(v, "round_robin", "fixed")).OverridePropertyName("strategy").WithMessage("The strategy is not valid.");
        _ = RuleFor(c => c.AssigneeUserIds).NotEmpty().When(c => c.Id is null).OverridePropertyName("assignee_user_ids");
        _ = RuleFor(c => c.AssigneeUserIds)
            .Must(v => v is null || (v.Count is > 0 and <= 100 && v.Distinct().Take(v.Count + 1).Count() == v.Count))
            .OverridePropertyName("assignee_user_ids")
            .WithMessage("Choose from 1 to 100 different people.");
        _ = RuleFor(c => c.Conditions)
            .Must(v => v is null || !(v.EmployeeMin > v.EmployeeMax))
            .OverridePropertyName("conditions.employee_max")
            .WithMessage("The maximum cannot be lower than the minimum.");
        _ = RuleFor(c => c.Conditions)
            .Must(v => v?.Countries is null || v.Countries.All(x => x.Length == 2))
            .OverridePropertyName("conditions.countries")
            .WithMessage("Use the two letters of the country.");
        _ = RuleFor(c => c.Conditions)
            .Must(v => v?.Ratings is null || v.Ratings.All(x => CrmChoices.Allows(x, "cold", "warm", "hot")))
            .OverridePropertyName("conditions.ratings")
            .WithMessage("The rating is not valid.");
    }
}

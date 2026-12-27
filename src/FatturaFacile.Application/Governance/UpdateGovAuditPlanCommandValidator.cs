// <copyright file="UpdateGovAuditPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="UpdateGovAuditPlanCommand"/>.</summary>
public sealed class UpdateGovAuditPlanCommandValidator : AbstractValidator<UpdateGovAuditPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGovAuditPlanCommandValidator"/> class.</summary>
    public UpdateGovAuditPlanCommandValidator()
    {
        _ = RuleFor(c => c.Input.Year).NotNull().InclusiveBetween(2000, 2100).OverridePropertyName("year").When(c => c.Input.YearSent);
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovAuditPlanLimits.TitleMaxLength).OverridePropertyName("title").When(c => c.Input.TitleSent);
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovAuditPlanLimits.TextMaxLength).OverridePropertyName("description");
    }
}

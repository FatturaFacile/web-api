// <copyright file="CreateGovAuditPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="CreateGovAuditPlanCommand"/>.</summary>
public sealed class CreateGovAuditPlanCommandValidator : AbstractValidator<CreateGovAuditPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGovAuditPlanCommandValidator"/> class.</summary>
    public CreateGovAuditPlanCommandValidator()
    {
        _ = RuleFor(c => c.Input.Year).NotNull().InclusiveBetween(2000, 2100).OverridePropertyName("year");
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovAuditPlanLimits.TitleMaxLength).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovAuditPlanLimits.TextMaxLength).OverridePropertyName("description");
    }
}

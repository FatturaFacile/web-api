// <copyright file="CreateGovRiskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="CreateGovRiskCommand"/>.</summary>
public sealed class CreateGovRiskCommandValidator : AbstractValidator<CreateGovRiskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGovRiskCommandValidator"/> class.</summary>
    public CreateGovRiskCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.Category).Must(v => v is not null && GovRiskCategories.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported category.").OverridePropertyName("category");
        _ = RuleFor(c => c.Input.Likelihood).NotNull().InclusiveBetween(1, 5).OverridePropertyName("likelihood");
        _ = RuleFor(c => c.Input.Impact).NotNull().InclusiveBetween(1, 5).OverridePropertyName("impact");
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.ResidualLikelihood).InclusiveBetween(1, 5).OverridePropertyName("residual_likelihood");
        _ = RuleFor(c => c.Input.ResidualImpact).InclusiveBetween(1, 5).OverridePropertyName("residual_impact");
        _ = RuleFor(c => c.Input.ResidualLikelihood).NotNull().When(c => c.Input.ResidualImpact is not null).OverridePropertyName("residual_likelihood");
        _ = RuleFor(c => c.Input.ResidualImpact).NotNull().When(c => c.Input.ResidualLikelihood is not null).OverridePropertyName("residual_impact");
        _ = RuleFor(c => c.Input.Treatment).Must(v => v is null || GovRiskTreatments.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported treatment.").OverridePropertyName("treatment");
        _ = RuleFor(c => c.Input.TreatmentNotes).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("treatment_notes");
    }
}

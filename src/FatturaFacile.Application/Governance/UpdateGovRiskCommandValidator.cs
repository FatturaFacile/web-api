// <copyright file="UpdateGovRiskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="UpdateGovRiskCommand"/>.</summary>
public sealed class UpdateGovRiskCommandValidator : AbstractValidator<UpdateGovRiskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGovRiskCommandValidator"/> class.</summary>
    public UpdateGovRiskCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title").When(c => c.Input.TitleSent);
        _ = RuleFor(c => c.Input.Category).Must(v => v is not null && GovRiskCategories.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported category.").OverridePropertyName("category").When(c => c.Input.CategorySent);
        _ = RuleFor(c => c.Input.Likelihood).NotNull().InclusiveBetween(1, 5).OverridePropertyName("likelihood").When(c => c.Input.LikelihoodSent);
        _ = RuleFor(c => c.Input.Impact).NotNull().InclusiveBetween(1, 5).OverridePropertyName("impact").When(c => c.Input.ImpactSent);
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

// <copyright file="UpdateGovFindingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="UpdateGovFindingCommand"/>.</summary>
public sealed class UpdateGovFindingCommandValidator : AbstractValidator<UpdateGovFindingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGovFindingCommandValidator"/> class.</summary>
    public UpdateGovFindingCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title").When(c => c.Input.TitleSent);
        _ = RuleFor(c => c.Input.Severity).Must(v => v is not null && GovSeverities.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported severity.").OverridePropertyName("severity").When(c => c.Input.SeveritySent);
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.Recommendation).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("recommendation");
    }
}

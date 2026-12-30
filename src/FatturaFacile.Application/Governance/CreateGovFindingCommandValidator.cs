// <copyright file="CreateGovFindingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="CreateGovFindingCommand"/>.</summary>
public sealed class CreateGovFindingCommandValidator : AbstractValidator<CreateGovFindingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGovFindingCommandValidator"/> class.</summary>
    public CreateGovFindingCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.Severity).Must(v => v is not null && GovSeverities.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported severity.").OverridePropertyName("severity");
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.Recommendation).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("recommendation");
        _ = RuleFor(c => c.Input.Source).Must(v => v is not null && GovFindingSources.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported source.").OverridePropertyName("source");
        _ = RuleFor(c => c.Input.AuditId).NotNull().When(c => string.Equals(c.Input.Source, GovFindingSources.Audit, StringComparison.Ordinal)).OverridePropertyName("audit_id");
        _ = RuleFor(c => c.Input.ControlId).NotNull().When(c => string.Equals(c.Input.Source, GovFindingSources.ControlTest, StringComparison.Ordinal)).OverridePropertyName("control_id");
    }
}

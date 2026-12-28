// <copyright file="UpdateGovControlCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="UpdateGovControlCommand"/>.</summary>
public sealed class UpdateGovControlCommandValidator : AbstractValidator<UpdateGovControlCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGovControlCommandValidator"/> class.</summary>
    public UpdateGovControlCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title").When(c => c.Input.TitleSent);
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.ControlType).Must(v => v is not null && GovControlTypes.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported control type.").OverridePropertyName("control_type").When(c => c.Input.ControlTypeSent);
        _ = RuleFor(c => c.Input.Frequency).Must(v => v is not null && GovControlFrequencies.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported frequency.").OverridePropertyName("frequency").When(c => c.Input.FrequencySent);
        _ = RuleFor(c => c.Input.FrameworkReference).MaximumLength(GovControl.FrameworkReferenceMaxLength).OverridePropertyName("framework_reference");
        _ = RuleFor(c => c.Input.Status).Must(v => v is not null && GovControlStatuses.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported status.").OverridePropertyName("status").When(c => c.Input.StatusSent);
    }
}

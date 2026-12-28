// <copyright file="SaveMaintenanceWindowCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="SaveMaintenanceWindowCommand"/>.</summary>
public sealed class SaveMaintenanceWindowCommandValidator : AbstractValidator<SaveMaintenanceWindowCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveMaintenanceWindowCommandValidator"/> class.</summary>
    public SaveMaintenanceWindowCommandValidator()
    {
        _ = RuleFor(c => c.Title).NotEmpty().MaximumLength(190).OverridePropertyName("title");
        _ = RuleFor(c => c.Message).MaximumLength(4000).OverridePropertyName("message");
        _ = RuleFor(c => c.Components).Must(v => v is null || v.Count <= 5).WithMessage("A window names at most 5 components.").OverridePropertyName("components");
        _ = RuleForEach(c => c.Components).Must(v => StatusComponents.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The status component does not exist.").OverridePropertyName("components");
        _ = RuleFor(c => c.StartsAt).NotNull().OverridePropertyName("starts_at");
        _ = RuleFor(c => c.EndsAt).NotNull().OverridePropertyName("ends_at");
        _ = RuleFor(c => c.EndsAt).Must((command, end) => end > command.StartsAt)
            .When(c => c.StartsAt is not null && c.EndsAt is not null)
            .WithMessage("The end must be after the start.").OverridePropertyName("ends_at");
    }
}

// <copyright file="CreateDashboardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks a new dashboard.</summary>
public sealed class CreateDashboardCommandValidator : AbstractValidator<CreateDashboardCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDashboardCommandValidator"/> class.</summary>
    public CreateDashboardCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Description).MaximumLength(2000).OverridePropertyName("description");
        _ = RuleFor(c => c.Visibility)
            .Must(v => v is null || BiVocabulary.SelectableVisibilities.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected visibility is invalid.")
            .OverridePropertyName("visibility");
        _ = RuleFor(c => c.Filters).Custom((filters, context) =>
        {
            foreach (var (field, message) in DashboardFilters.Errors(filters))
            {
                context.AddFailure(field, message);
            }
        });
    }
}

// <copyright file="UpdateDashboardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the changes of a dashboard.</summary>
public sealed class UpdateDashboardCommandValidator : AbstractValidator<UpdateDashboardCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDashboardCommandValidator"/> class.</summary>
    public UpdateDashboardCommandValidator()
    {
        _ = When(c => c.Name.HasValue, () => RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(160).OverridePropertyName("name"));
        _ = RuleFor(c => c.Description.Value).MaximumLength(2000).OverridePropertyName("description");
        _ = When(c => c.Visibility.HasValue, () => RuleFor(c => c.Visibility.Value)
            .Must(v => v is not null && BiVocabulary.SelectableVisibilities.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected visibility is invalid.")
            .OverridePropertyName("visibility"));
        _ = RuleFor(c => c.Filters).Custom((filters, context) =>
        {
            foreach (var (field, message) in DashboardFilters.Errors(filters.Value))
            {
                context.AddFailure(field, message);
            }
        });
    }
}

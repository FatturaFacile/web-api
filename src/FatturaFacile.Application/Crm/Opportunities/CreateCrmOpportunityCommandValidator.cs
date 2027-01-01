// <copyright file="CreateCrmOpportunityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Validates <see cref="CreateCrmOpportunityCommand"/>.</summary>
public sealed class CreateCrmOpportunityCommandValidator : AbstractValidator<CreateCrmOpportunityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCrmOpportunityCommandValidator"/> class.</summary>
    public CreateCrmOpportunityCommandValidator()
    {
        _ = RuleFor(c => c.AccountId).NotNull();
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(200);
        _ = RuleFor(c => c.Amount).NotNull().GreaterThanOrEqualTo(0m);
        _ = RuleFor(c => c.Currency).Length(3).When(c => c.Currency is not null);
        _ = RuleFor(c => c.ForecastCategory).Must(v => v is null || CrmForecastCategories.All.Contains(v, StringComparer.Ordinal)).WithMessage("The forecast category is not valid.");
        _ = RuleFor(c => c.DiscountPercentage).InclusiveBetween(0m, 100m).When(c => c.DiscountPercentage is not null);
        _ = RuleForEach(c => c.LineItems).ChildRules(line =>
        {
            _ = line.RuleFor(l => l.Description).NotEmpty().MaximumLength(255);
            _ = line.RuleFor(l => l.Quantity).GreaterThanOrEqualTo(0.01m);
            _ = line.RuleFor(l => l.UnitPrice).GreaterThanOrEqualTo(0m);
            _ = line.RuleFor(l => l.DiscountPercent).InclusiveBetween(0m, 100m);
        });
    }
}

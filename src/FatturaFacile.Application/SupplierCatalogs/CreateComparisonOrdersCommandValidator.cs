// <copyright file="CreateComparisonOrdersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="CreateComparisonOrdersCommand"/>.</summary>
public sealed class CreateComparisonOrdersCommandValidator : AbstractValidator<CreateComparisonOrdersCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateComparisonOrdersCommandValidator"/> class.
    /// </summary>
    public CreateComparisonOrdersCommandValidator()
    {
        _ = RuleFor(c => c.Input.Allocations).NotEmpty().Must(v => v is null || v.Count <= 500).OverridePropertyName("allocations");
        _ = RuleFor(c => c.Input.Allocations).Must(v => v?.All(a => a.ItemId is not null && a.Quantity is > 0m) != false).OverridePropertyName("allocations");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}

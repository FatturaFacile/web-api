// <copyright file="DataFilterValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Validates the row filters.</summary>
public sealed class DataFilterValidator : AbstractValidator<DataFilter>
{
    /// <summary>Initializes a new instance of the <see cref="DataFilterValidator"/> class.</summary>
    public DataFilterValidator()
    {
        _ = RuleFor(f => f.Search).MaximumLength(120);
        _ = RuleFor(f => f.Filter).Must(f => f?.Values.All(v => v.Length <= 120) != false).WithMessage("A filter value is too long.");
        _ = RuleFor(f => f.To).Must((f, to) => to is null || f.From is null || to >= f.From).WithMessage("The end day precedes the start day.");
    }
}

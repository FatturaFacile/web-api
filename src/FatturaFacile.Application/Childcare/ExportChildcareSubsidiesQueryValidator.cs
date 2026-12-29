// <copyright file="ExportChildcareSubsidiesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="ExportChildcareSubsidiesQuery"/>.</summary>
public sealed class ExportChildcareSubsidiesQueryValidator : AbstractValidator<ExportChildcareSubsidiesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportChildcareSubsidiesQueryValidator"/> class.</summary>
    public ExportChildcareSubsidiesQueryValidator()
    {
        _ = RuleFor(x => x.Period).Must(period => ChildcareClock.TryParseMonth(period, out _)).WithMessage("The period must have the format yyyy-MM.");
        _ = RuleFor(x => x.Canton).Length(2).When(x => !string.IsNullOrEmpty(x.Canton));
    }
}

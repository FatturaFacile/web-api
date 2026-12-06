// <copyright file="ContainPrivacyBreachCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Validates <see cref="ContainPrivacyBreachCommand"/>.
/// </summary>
public sealed class ContainPrivacyBreachCommandValidator : AbstractValidator<ContainPrivacyBreachCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ContainPrivacyBreachCommandValidator"/> class.
    /// </summary>
    public ContainPrivacyBreachCommandValidator()
    {
        _ = RuleFor(c => c.MitigationMeasures).OptionalText("mitigation_measures", PrivacyDataBreach.NoteMaxLength);
    }
}

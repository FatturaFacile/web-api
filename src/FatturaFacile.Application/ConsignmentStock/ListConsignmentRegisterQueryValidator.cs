// <copyright file="ListConsignmentRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="ListConsignmentRegisterQuery"/>.
/// </summary>
public sealed class ListConsignmentRegisterQueryValidator : AbstractValidator<ListConsignmentRegisterQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListConsignmentRegisterQueryValidator"/> class.
    /// </summary>
    public ListConsignmentRegisterQueryValidator()
    {
        _ = RuleFor(q => q.MovementType).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.MovementTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("movement_type").WithMessage("The selected movement type is invalid.");
        _ = RuleFor(q => q.IntrastatSection).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.IntrastatSections.Contains(v, StringComparer.Ordinal)).OverridePropertyName("intrastat_section").WithMessage("The selected intrastat section is invalid.");
        _ = RuleFor(q => q.To)
            .GreaterThanOrEqualTo(q => q.From)
            .When(q => q.From != null && q.To != null)
            .OverridePropertyName("to");
    }
}

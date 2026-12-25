// <copyright file="ListCustomsAssessmentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Validates <see cref="ListCustomsAssessmentsQuery"/>.</summary>
public sealed class ListCustomsAssessmentsQueryValidator : AbstractValidator<ListCustomsAssessmentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCustomsAssessmentsQueryValidator"/> class.</summary>
    public ListCustomsAssessmentsQueryValidator()
    {
        _ = RuleFor(q => q.Mrn).MaximumLength(30).OverridePropertyName("mrn");
        _ = RuleFor(q => q.DocumentType).MaximumLength(40).OverridePropertyName("document_type");
        _ = RuleFor(q => q.Direction)
            .Must(d => d is null || string.Equals(d, CustomsDeclarationTypes.Import, StringComparison.Ordinal) || string.Equals(d, CustomsDeclarationTypes.Export, StringComparison.Ordinal))
            .OverridePropertyName("direction")
            .WithMessage("The selected direction is invalid.");
    }
}

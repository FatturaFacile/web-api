// <copyright file="CompleteDataSubjectRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Validates <see cref="CompleteDataSubjectRequestCommand"/>.</summary>
public sealed class CompleteDataSubjectRequestCommandValidator : AbstractValidator<CompleteDataSubjectRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteDataSubjectRequestCommandValidator"/> class.</summary>
    public CompleteDataSubjectRequestCommandValidator()
    {
        _ = RuleFor(x => x.Outcome).NotEmpty().MaximumLength(10000);
    }
}

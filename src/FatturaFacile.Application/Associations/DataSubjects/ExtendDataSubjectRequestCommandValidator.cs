// <copyright file="ExtendDataSubjectRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Validates <see cref="ExtendDataSubjectRequestCommand"/>.</summary>
public sealed class ExtendDataSubjectRequestCommandValidator : AbstractValidator<ExtendDataSubjectRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExtendDataSubjectRequestCommandValidator"/> class.</summary>
    public ExtendDataSubjectRequestCommandValidator()
    {
        _ = RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

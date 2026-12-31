// <copyright file="RejectDataSubjectRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Validates <see cref="RejectDataSubjectRequestCommand"/>.</summary>
public sealed class RejectDataSubjectRequestCommandValidator : AbstractValidator<RejectDataSubjectRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectDataSubjectRequestCommandValidator"/> class.</summary>
    public RejectDataSubjectRequestCommandValidator()
    {
        _ = RuleFor(x => x.Outcome).NotEmpty().MaximumLength(10000);
    }
}

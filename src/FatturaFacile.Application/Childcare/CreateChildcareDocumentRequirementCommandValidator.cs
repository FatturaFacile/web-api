// <copyright file="CreateChildcareDocumentRequirementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareDocumentRequirementCommand"/>.</summary>
public sealed class CreateChildcareDocumentRequirementCommandValidator : AbstractValidator<CreateChildcareDocumentRequirementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareDocumentRequirementCommandValidator"/> class.</summary>
    public CreateChildcareDocumentRequirementCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}

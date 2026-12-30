// <copyright file="CreateTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="CreateTemplateCommand"/>.</summary>
public sealed class CreateTemplateCommandValidator : TemplateValidator<CreateTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTemplateCommandValidator"/> class.</summary>
    public CreateTemplateCommandValidator()
        : base(c => c.Input)
    {
    }
}

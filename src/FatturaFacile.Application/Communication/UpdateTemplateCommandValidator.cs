// <copyright file="UpdateTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="UpdateTemplateCommand"/>.</summary>
public sealed class UpdateTemplateCommandValidator : TemplateValidator<UpdateTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateTemplateCommandValidator"/> class.</summary>
    public UpdateTemplateCommandValidator()
        : base(c => c.Input)
    {
    }
}

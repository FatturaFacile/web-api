// <copyright file="CreateToolDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools;

/// <summary>Validates <see cref="CreateToolDocumentCommand"/>.</summary>
public sealed class CreateToolDocumentCommandValidator : ToolDocumentValidator<CreateToolDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateToolDocumentCommandValidator"/> class.</summary>
    public CreateToolDocumentCommandValidator()
        : base(c => c.Input)
    {
    }
}

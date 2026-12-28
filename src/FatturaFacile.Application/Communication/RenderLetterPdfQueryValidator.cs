// <copyright file="RenderLetterPdfQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="RenderLetterPdfQuery"/>.</summary>
public sealed class RenderLetterPdfQueryValidator : TemplatePreviewValidator<RenderLetterPdfQuery>
{
    /// <summary>Initializes a new instance of the <see cref="RenderLetterPdfQueryValidator"/> class.</summary>
    public RenderLetterPdfQueryValidator()
        : base(q => q.Input)
    {
    }
}

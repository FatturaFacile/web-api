// <copyright file="PreviewTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="PreviewTemplateQuery"/>.</summary>
public sealed class PreviewTemplateQueryValidator : TemplatePreviewValidator<PreviewTemplateQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewTemplateQueryValidator"/> class.</summary>
    public PreviewTemplateQueryValidator()
        : base(q => q.Input)
    {
    }
}

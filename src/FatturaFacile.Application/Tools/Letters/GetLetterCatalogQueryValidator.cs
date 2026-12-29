// <copyright file="GetLetterCatalogQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Documents;
using FluentValidation;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Validates <see cref="GetLetterCatalogQuery"/>.</summary>
public sealed class GetLetterCatalogQueryValidator : AbstractValidator<GetLetterCatalogQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetLetterCatalogQueryValidator"/> class.</summary>
    public GetLetterCatalogQueryValidator()
    {
        _ = RuleFor(q => q.Language).Must(ToolDocumentLanguages.IsKnown).WithMessage("The language is unknown.").OverridePropertyName("language");
    }
}

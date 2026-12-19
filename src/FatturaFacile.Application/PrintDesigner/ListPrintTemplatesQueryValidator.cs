// <copyright file="ListPrintTemplatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="ListPrintTemplatesQuery"/>.</summary>
public sealed class ListPrintTemplatesQueryValidator : AbstractValidator<ListPrintTemplatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPrintTemplatesQueryValidator"/> class.</summary>
    public ListPrintTemplatesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => PrintTemplateFilterRules.Check(query.Filter, context));
    }
}

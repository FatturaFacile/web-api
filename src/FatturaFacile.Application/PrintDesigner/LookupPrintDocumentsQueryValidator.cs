// <copyright file="LookupPrintDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="LookupPrintDocumentsQuery"/>.</summary>
public sealed class LookupPrintDocumentsQueryValidator : AbstractValidator<LookupPrintDocumentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="LookupPrintDocumentsQueryValidator"/> class.</summary>
    public LookupPrintDocumentsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => PrintTemplateFilterRules.Check(query.Filter, context));
    }
}

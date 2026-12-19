// <copyright file="ListPrintBindingFieldsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="ListPrintBindingFieldsQuery"/>.</summary>
public sealed class ListPrintBindingFieldsQueryValidator : AbstractValidator<ListPrintBindingFieldsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPrintBindingFieldsQueryValidator"/> class.</summary>
    public ListPrintBindingFieldsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => PrintTemplateFilterRules.Check(query.Filter, context));
    }
}

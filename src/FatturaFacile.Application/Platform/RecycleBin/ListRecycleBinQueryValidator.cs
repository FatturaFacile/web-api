// <copyright file="ListRecycleBinQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Validates <see cref="ListRecycleBinQuery"/>.</summary>
public sealed class ListRecycleBinQueryValidator : AbstractValidator<ListRecycleBinQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRecycleBinQueryValidator"/> class.</summary>
    public ListRecycleBinQueryValidator()
    {
        _ = RuleFor(q => q.Type).Must(t => t is not null && RecycleBinCatalog.Has(t)).OverridePropertyName("type");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page");
    }
}

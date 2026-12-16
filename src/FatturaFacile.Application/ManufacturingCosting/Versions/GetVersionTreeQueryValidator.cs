// <copyright file="GetVersionTreeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Validates <see cref="GetVersionTreeQuery"/>.</summary>
public sealed class GetVersionTreeQueryValidator : AbstractValidator<GetVersionTreeQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetVersionTreeQueryValidator"/> class.</summary>
    public GetVersionTreeQueryValidator()
    {
        this.Check((query, failures) => QueryRules.Uuid(failures, "root_item_id", query.RootItemId));
    }
}

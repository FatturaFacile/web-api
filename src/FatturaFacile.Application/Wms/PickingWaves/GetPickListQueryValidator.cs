// <copyright file="GetPickListQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Validates <see cref="GetPickListQuery"/>.</summary>
public sealed class GetPickListQueryValidator : AbstractValidator<GetPickListQuery>
{
    private static readonly string[] Formats = ["json", "html", "pdf"];

    /// <summary>Initializes a new instance of the <see cref="GetPickListQueryValidator"/> class.</summary>
    public GetPickListQueryValidator()
    {
        this.Check((query, failures) => WmsRules.ChoiceFilter(failures, "format", query.Format, Formats));
    }
}

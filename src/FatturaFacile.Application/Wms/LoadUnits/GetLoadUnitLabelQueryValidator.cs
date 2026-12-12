// <copyright file="GetLoadUnitLabelQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates <see cref="GetLoadUnitLabelQuery"/>.
/// </summary>
public sealed class GetLoadUnitLabelQueryValidator : AbstractValidator<GetLoadUnitLabelQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetLoadUnitLabelQueryValidator"/> class.
    /// </summary>
    public GetLoadUnitLabelQueryValidator()
    {
        this.Check((query, failures) => WmsRules.ChoiceFilter(failures, "format", query.Format, LoadUnitLabelFormats.All));
    }
}

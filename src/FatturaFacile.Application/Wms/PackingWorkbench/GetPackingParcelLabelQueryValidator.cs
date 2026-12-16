// <copyright file="GetPackingParcelLabelQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="GetPackingParcelLabelQuery"/>.</summary>
public sealed class GetPackingParcelLabelQueryValidator : AbstractValidator<GetPackingParcelLabelQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPackingParcelLabelQueryValidator"/> class.</summary>
    public GetPackingParcelLabelQueryValidator()
    {
        this.Check((query, failures) => WmsRules.ChoiceFilter(failures, "format", query.Format, PackingWorkbenchRules.LabelFormats));
    }
}

// <copyright file="GetPackingSessionListQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="GetPackingSessionListQuery"/>.</summary>
public sealed class GetPackingSessionListQueryValidator : AbstractValidator<GetPackingSessionListQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPackingSessionListQueryValidator"/> class.</summary>
    public GetPackingSessionListQueryValidator()
    {
        this.Check((query, failures) => WmsRules.ChoiceFilter(failures, "format", query.Format, PackingWorkbenchRules.ListFormats));
    }
}

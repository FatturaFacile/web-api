// <copyright file="GetWmsCountSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>Validates <see cref="GetWmsCountSummaryQuery"/>.</summary>
public sealed class GetWmsCountSummaryQueryValidator : AbstractValidator<GetWmsCountSummaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetWmsCountSummaryQueryValidator"/> class.</summary>
    public GetWmsCountSummaryQueryValidator()
    {
        this.Check((query, failures) => WmsRules.BooleanFilter(failures, "reveal", query.Reveal));
    }
}

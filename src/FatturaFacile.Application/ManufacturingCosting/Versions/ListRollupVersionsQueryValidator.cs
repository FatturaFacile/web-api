// <copyright file="ListRollupVersionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Validates <see cref="ListRollupVersionsQuery"/>.</summary>
public sealed class ListRollupVersionsQueryValidator : AbstractValidator<ListRollupVersionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRollupVersionsQueryValidator"/> class.</summary>
    public ListRollupVersionsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.WholeNumber(failures, "fiscal_year", query.FiscalYear, required: false, 0, 9999);
            QueryRules.OneOf(failures, "status", query.Status, CostingContract.Statuses);
        });
    }
}

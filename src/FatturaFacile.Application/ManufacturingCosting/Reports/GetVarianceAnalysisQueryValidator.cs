// <copyright file="GetVarianceAnalysisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Validates <see cref="GetVarianceAnalysisQuery"/>.</summary>
public sealed class GetVarianceAnalysisQueryValidator : AbstractValidator<GetVarianceAnalysisQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetVarianceAnalysisQueryValidator"/> class.</summary>
    /// <param name="structure">The production structure.</param>
    /// <param name="orders">The production orders.</param>
    public GetVarianceAnalysisQueryValidator(IProductionStructureSource structure, IProductionOrderSource orders)
    {
        this.Check((query, failures) => CostingReportRules.Check(failures, query.Filter));
        this.CheckLookups((query, failures, cancellationToken) => CostingReportRules.CheckReferencesAsync(failures, query.Filter, structure, orders, cancellationToken));
    }
}

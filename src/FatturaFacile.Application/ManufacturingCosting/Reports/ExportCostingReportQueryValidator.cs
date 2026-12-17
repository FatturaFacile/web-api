// <copyright file="ExportCostingReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Validates <see cref="ExportCostingReportQuery"/>.</summary>
public sealed class ExportCostingReportQueryValidator : AbstractValidator<ExportCostingReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportCostingReportQueryValidator"/> class.</summary>
    /// <param name="structure">The production structure.</param>
    /// <param name="orders">The production orders.</param>
    public ExportCostingReportQueryValidator(IProductionStructureSource structure, IProductionOrderSource orders)
    {
        this.Check((query, failures) =>
        {
            CostingReportRules.Check(failures, query.Filter);
            QueryRules.OneOf(failures, "dataset", query.Dataset, CostingReportRules.Datasets);
            QueryRules.OneOf(failures, "format", query.Format, CostingReportRules.Formats);
        });
        this.CheckLookups((query, failures, cancellationToken) => CostingReportRules.CheckReferencesAsync(failures, query.Filter, structure, orders, cancellationToken));
    }
}

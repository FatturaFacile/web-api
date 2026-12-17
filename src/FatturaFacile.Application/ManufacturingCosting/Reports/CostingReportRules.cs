// <copyright file="CostingReportRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The rules of the report filters.</summary>
public static class CostingReportRules
{
    /// <summary>The exportable datasets.</summary>
    public static readonly IReadOnlyList<string> Datasets = ["variance", "wip"];

    /// <summary>The export formats.</summary>
    public static readonly IReadOnlyList<string> Formats = ["csv", "xlsx", "pdf", "json"];

    private static readonly string[] Categories = ["material", "labor", "machine", "subcontracting", "overhead"];

    /// <summary>Checks the filters.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The filters.</param>
    public static void Check(ICollection<ValidationFailure> failures, CostingReportFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var from = QueryRules.Date(failures, "from", filter.From);
        var to = QueryRules.Date(failures, "to", filter.To);
        if (from is not null && to < from)
        {
            ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
        }

        if (filter.DepartmentCode?.Length > 40)
        {
            ContractRules.Add(failures, "department_code", "The department code field must not be greater than 40 characters.");
        }

        QueryRules.Uuid(failures, "work_center_id", filter.WorkCenterId);
        QueryRules.Uuid(failures, "item_id", filter.ItemId);
        QueryRules.OneOf(failures, "category", filter.Category, Categories);
        QueryRules.OneOf(failures, "standard", filter.Standard, CostingContract.ValuationStandards);
        QueryRules.WholeNumber(failures, "fiscal_year", filter.FiscalYear, required: false, 2000, 2100);
    }

    /// <summary>Checks that the referenced work center and item exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The filters.</param>
    /// <param name="structure">The production structure.</param>
    /// <param name="orders">The production orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckReferencesAsync(ICollection<ValidationFailure> failures, CostingReportFilter filter, IProductionStructureSource structure, IProductionOrderSource orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(orders);
        return CheckReferencesCoreAsync(failures, filter, structure, orders, cancellationToken);
    }

    private static async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, CostingReportFilter filter, IProductionStructureSource structure, IProductionOrderSource orders, CancellationToken cancellationToken)
    {
        if (Guid.TryParse(filter.ItemId, out var itemId) && await structure.FindItemAsync(itemId, cancellationToken).ConfigureAwait(false) is null)
        {
            ContractRules.Add(failures, "item_id", "The selected item id is invalid.");
        }

        if (Guid.TryParse(filter.WorkCenterId, out var centerId) && (await orders.ListWorkCentersAsync([centerId], cancellationToken).ConfigureAwait(false)).Count == 0)
        {
            ContractRules.Add(failures, "work_center_id", "The selected work center id is invalid.");
        }
    }
}

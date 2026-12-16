// <copyright file="IndustrialCostingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.IndustrialCosting.Common;

/// <summary>The business errors of the industrial cost accounting (Laravel "industrial_costing.errors").</summary>
public static class IndustrialCostingErrors
{
    /// <summary>The center does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CenterNotFound() => new("industrial_cost_center_not_found", "The cost center was not found.", parameters: null);

    /// <summary>The driver does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DriverNotFound() => new("industrial_driver_not_found", "The allocation driver was not found.", parameters: null);

    /// <summary>The run does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException RunNotFound() => new("industrial_run_not_found", "The allocation run was not found.", parameters: null);

    /// <summary>The pool does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException PoolNotFound() => new("industrial_abc_pool_not_found", "The activity pool was not found.", parameters: null);

    /// <summary>The period has no valuation.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ValuationNotFound() => new("industrial_valuation_not_found", "No valuation was found for the period.", parameters: null);

    /// <summary>The pool code is taken.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PoolCodeTaken() => new("industrial_abc_pool_code_taken", "code", "The code has already been taken.");

    /// <summary>The pool names an unknown center.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PoolCenterMissing() => new("industrial_abc_pool_center_missing", "cost_center_id", "The cost center does not exist.");

    /// <summary>The pool names an unknown driver.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PoolDriverMissing() => new("industrial_abc_pool_driver_missing", "driver_id", "The allocation driver does not exist.");

    /// <summary>The costing names an unknown run.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AbcRunMissing() => new("industrial_abc_run_missing", "run_id", "The allocation run does not exist.");

    /// <summary>The center code is taken.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CenterCodeTaken() => new("industrial_cost_center_code_taken", "code", "The code has already been taken.");

    /// <summary>The driver code is taken.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DriverCodeTaken() => new("industrial_driver_code_taken", "code", "The code has already been taken.");

    /// <summary>The parent is not a center of the company.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ParentMissing() => new("industrial_cost_center_parent_missing", "parent_id", "The parent cost center does not exist.");

    /// <summary>The hierarchy would loop.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException Cycle() => new("industrial_cost_center_cycle", "parent_id", "A cost center cannot be a child of itself or of its descendants.");

    /// <summary>The center has children.</summary>
    /// <returns>The error.</returns>
    public static ConflictException HasChildren() => new("industrial_cost_center_has_children", "The cost center has child centers.");

    /// <summary>The center has results.</summary>
    /// <returns>The error.</returns>
    public static ConflictException InUse() => new("industrial_cost_center_in_use", "The cost center has allocation results and cannot be deleted.");

    /// <summary>The driver is a shared default.</summary>
    /// <returns>The error.</returns>
    public static ConflictException GlobalDriver() => new("industrial_global_driver_read_only", "Shared default drivers cannot be changed.");

    /// <summary>A center supplies itself.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SelfAllocation() => new("industrial_matrix_self_allocation", "cells", "A cost center cannot allocate to itself.");

    /// <summary>A cell names an unknown center.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CellCenterMissing() => new("industrial_matrix_center_missing", "cells", "A cost center of the matrix does not exist.");

    /// <summary>A cell names an unknown driver.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CellDriverMissing() => new("industrial_matrix_driver_missing", "cells", "A driver of the matrix does not exist.");

    /// <summary>There is nothing to absorb the costs.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoProductionCenter() =>
        new("industrial_no_production_center", "cost_centers", "At least one active production cost center is required.");

    /// <summary>The period is already closed.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>The error.</returns>
    public static ConflictException PeriodClosed(int year, int month)
    {
        var monthText = month.ToString("00", CultureInfo.InvariantCulture);
        var yearText = year.ToString(CultureInfo.InvariantCulture);
        return new ConflictException(
            "industrial_period_already_closed",
            $"The period {monthText}/{yearText} is already closed.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = year, ["month"] = month });
    }

    /// <summary>The mutual services cannot be solved.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SingularMatrix() =>
        new("industrial_reciprocal_matrix_singular", "allocation_method", "The reciprocal allocation has no solution: a group of service centers only serves itself.");
}

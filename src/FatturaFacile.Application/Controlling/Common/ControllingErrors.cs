// <copyright file="ControllingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Controlling.Common;

/// <summary>The business errors of the controlling module (the Laravel validation messages on "request" and the 404 of a missing record).</summary>
public static class ControllingErrors
{
    /// <summary>The cost center does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CostCenterNotFound() =>
        new("controlling_cost_center_not_found", "The cost center was not found.", parameters: null);

    /// <summary>The job does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException JobNotFound() =>
        new("controlling_job_not_found", "The job was not found.", parameters: null);

    /// <summary>A cost center with children cannot be deleted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CostCenterHasChildren() =>
        Request("controlling_cost_center_has_children", "A cost center with children cannot be deleted.");

    /// <summary>A cost center cannot be moved under one of its own descendants.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CostCenterCycle() =>
        Request("controlling_cost_center_cycle", "A cost center cannot be moved under one of its own descendants.");

    /// <summary>The allocation rule does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AllocationRuleNotFound() =>
        new("controlling_allocation_rule_not_found", "The allocation rule was not found.", parameters: null);

    /// <summary>The allocation run does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AllocationRunNotFound() =>
        new("controlling_allocation_run_not_found", "The allocation run was not found.", parameters: null);

    /// <summary>The month already holds a posted run.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AllocationAlreadyPosted() =>
        Request("controlling_allocation_already_posted", "An allocation run is already posted for this period: reverse it first.");

    /// <summary>No rule moves anything in the month.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AllocationNothingToAllocate() =>
        Request("controlling_allocation_nothing", "Nothing to allocate for this period.");

    /// <summary>The run was already reversed.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AllocationRunNotPosted() =>
        Request("controlling_allocation_not_posted", "Only a posted allocation run can be reversed.");

    private static FieldRuleViolationException Request(string code, string message) =>
        new(code, "request", message);
}

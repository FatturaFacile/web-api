// <copyright file="EvmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The failures of the profitability and earned value routes and of the control tower.</summary>
public static class EvmErrors
{
    /// <summary>The node is not a task of the project.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NodeNotInProject() =>
        new("prj_evm_node_not_in_project", "wbs_node_id", "The WBS node does not belong to the project.");

    /// <summary>No project carries a driver value.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NoDriverValue() =>
        new("prj_evm_no_driver_value", "driver", "No project has a value for the chosen driver in the period.");

    /// <summary>The derogation does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException DerogationNotFound() => new("prj_derogation_not_found", "Derogation not found.", parameters: null);

    /// <summary>The baseline cost line does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException WbsLineNotFound() => new("prj_wbs_line_not_found", "Baseline cost line not found.", parameters: null);

    /// <summary>Only pending derogations can be approved.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException ApproveOnlyPending(string status) =>
        new("prj_derogation_approve_only_pending", "Only pending derogations can be approved.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The derogation was already converted.</summary>
    /// <returns>The failure.</returns>
    public static ConflictException AlreadyConverted() =>
        new("prj_derogation_already_converted", "The derogation was already converted to a change order.");
}

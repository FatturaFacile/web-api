// <copyright file="GroupConsolidationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The refusals of the group consolidation module; the codes are those of the "CONS.ERR" keys of the frontend.</summary>
public static class GroupConsolidationErrors
{
    /// <summary>The perimeter does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException PerimeterNotFound() => new("perimeter_not_found", "Consolidation perimeter not found.", parameters: null);

    /// <summary>The node does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException NodeNotFound() => new("node_not_found", "Ownership node not found.", parameters: null);

    /// <summary>The code is in use.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PerimeterCodeTaken() => new("perimeter_code_taken", "A perimeter with this code already exists.");

    /// <summary>A change of a finalized perimeter.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PerimeterFinalized() => new("perimeter_finalized", "The perimeter is finalized: reopen it to change it.");

    /// <summary>The node code is in use.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NodeCodeTaken() => new("node_code_taken", "A node with this code already exists.");

    /// <summary>The node has subsidiaries.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NodeHasChildren() => new("node_has_children", "The node has subsidiaries: remove them first.");

    /// <summary>The parent is outside the perimeter.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ParentNotFound() => new("parent_not_found", "The parent is not part of the perimeter.");

    /// <summary>The parent is a subsidiary of the node.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException OwnershipCycle() => new("ownership_cycle", "The ownership chain contains a cycle.");

    /// <summary>The company is not accessible.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CompanyNotFound() => new("company_not_found", "Company not found.");
}

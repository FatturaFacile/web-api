// <copyright file="GroupConsolidationModules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The permission modules of the group consolidation.</summary>
public static class GroupConsolidationModules
{
    /// <summary>Finalizing and reopening a perimeter: owner, admin, accountant or a "finalize" permission.</summary>
    public const string Approval = "group_consolidation_approval";
}

// <copyright file="WorkflowDelegationScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>What a delegation covers.</summary>
public static class WorkflowDelegationScopes
{
    /// <summary>Every approval.</summary>
    public const string Everything = "all";

    /// <summary>Purchases.</summary>
    public const string Procurement = "procurement";

    /// <summary>Expenses; no subject type maps to it.</summary>
    public const string Expenses = "expenses";

    /// <summary>Sales documents.</summary>
    public const string Invoicing = "invoicing";

    /// <summary>Human resources.</summary>
    public const string HumanResources = "hr";

    /// <summary>Only the listed subject types.</summary>
    public const string Custom = "custom";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Everything, Procurement, Expenses, Invoicing, HumanResources, Custom];
}

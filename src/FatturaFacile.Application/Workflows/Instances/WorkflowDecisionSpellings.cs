// <copyright file="WorkflowDecisionSpellings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The spellings accepted for a decision.</summary>
public static class WorkflowDecisionSpellings
{
    /// <summary>Gets all accepted values.</summary>
    public static IReadOnlyList<string> All { get; } = ["approve", "reject", .. WorkflowDecisionTypes.All];

    /// <summary>The canonical decision.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static string Canonical(string value) => value switch
    {
        "approve" => WorkflowDecisionTypes.Approved,
        "reject" => WorkflowDecisionTypes.Rejected,
        _ => value,
    };
}

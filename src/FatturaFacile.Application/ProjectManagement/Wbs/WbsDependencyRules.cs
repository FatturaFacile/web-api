// <copyright file="WbsDependencyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>The field rules of the WBS links.</summary>
public static class WbsDependencyRules
{
    private const int LongestLag = 3650;

    /// <summary>Gets the link types.</summary>
    public static IReadOnlyList<string> Types { get; } = ["FS", "SS", "FF", "SF"];

    /// <summary>Checks type and lag.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="type">The type.</param>
    /// <param name="lag">The lag.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<string?> type, Optional<int?> lag)
    {
        ContractRules.OneOf(failures, "dependency_type", type, Presence.Optional, Types);
        if (lag.Value is < -LongestLag or > LongestLag)
        {
            ContractRules.Add(failures, "lag_days", "The lag days field must be between -3650 and 3650.");
        }
    }
}

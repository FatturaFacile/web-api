// <copyright file="CandidateStageRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The rules for moving a candidate application along the pipeline.</summary>
public static class CandidateStageRules
{
    /// <summary>Tells whether an application may move from a stage to another: hiring happens by hiring the candidate, a hired application stays, and a rejected one can only be reopened.</summary>
    /// <param name="from">The stage left.</param>
    /// <param name="to">The stage asked for.</param>
    /// <returns>True when the move is allowed.</returns>
    public static bool CanMove(string from, string to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        var reopening = string.Equals(from, ApplicationStages.Rejected, StringComparison.Ordinal) && string.Equals(to, ApplicationStages.Applied, StringComparison.Ordinal);
        var blocked = string.Equals(from, to, StringComparison.Ordinal) || string.Equals(to, ApplicationStages.Hired, StringComparison.Ordinal) || string.Equals(from, ApplicationStages.Hired, StringComparison.Ordinal);
        return !blocked && (reopening || !string.Equals(from, ApplicationStages.Rejected, StringComparison.Ordinal));
    }
}

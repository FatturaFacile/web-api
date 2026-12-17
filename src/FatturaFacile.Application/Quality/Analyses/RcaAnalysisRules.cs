// <copyright file="RcaAnalysisRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>The rules of the text fields of a root cause analysis.</summary>
public static class RcaAnalysisRules
{
    /// <summary>Collects the failures of the text fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the analysis is being opened.</param>
    public static void Check(ICollection<ValidationFailure> failures, RcaAnalysisFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "problem_statement", body.ProblemStatement, creating ? Presence.Required : Presence.RequiredWhenSent, 1000);
        ContractRules.Text(failures, "root_cause", body.RootCause, Presence.Optional, 4000);
        ContractRules.Text(failures, "verification_notes", body.VerificationNotes, Presence.Optional, 4000);
    }
}

// <copyright file="EightDActionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>The rules of the fields of an 8D action.</summary>
public static class EightDActionRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="title">Whether the title is required.</param>
    public static void Check(ICollection<ValidationFailure> failures, EightDActionFields body, Presence title)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "title", body.Title, title, 190);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 4000);
        ContractRules.Text(failures, "evidence_notes", body.EvidenceNotes, Presence.Optional, 5000);
    }
}

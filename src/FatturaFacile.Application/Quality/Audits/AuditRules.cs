// <copyright file="AuditRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>The rules of the audits.</summary>
/// <param name="references">The references of the quality records.</param>
public sealed class AuditRules(NonconformityReferences references)
{
    /// <summary>The longest checklist.</summary>
    public const int MaxChecklist = 500;

    /// <summary>Checks the sent fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the audit is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, AuditFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "title", body.Title, required, 190);
        ContractRules.Text(failures, "scope", body.Scope, Presence.Optional, 4000);
        ContractRules.OneOf(failures, "audit_type", body.AuditType, creating ? Presence.Optional : Presence.RequiredWhenSent, QualityVocabulary.AuditTypes);
        _ = ContractRules.Filled(failures, "planned_date", body.PlannedDate, required);
        ContractRules.Text(failures, "auditee", body.Auditee, Presence.Optional, 190);
    }

    /// <summary>Checks a new checklist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="checklist">The requirements.</param>
    public static void CheckChecklist(ICollection<ValidationFailure> failures, IReadOnlyList<AuditChecklistLine>? checklist)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (checklist is null)
        {
            return;
        }

        if (checklist.Count > MaxChecklist)
        {
            ContractRules.Add(failures, "checklist", "The checklist field must not have more than 500 items.");
            return;
        }

        for (var index = 0; index < checklist.Count; index++)
        {
            var key = "checklist." + index.ToString(CultureInfo.InvariantCulture);
            var line = checklist[index];
            ContractRules.Text(failures, key + ".clause", new Optional<string?>(line.Clause), Presence.Optional, 60);
            ContractRules.Text(failures, key + ".requirement", new Optional<string?>(line.Requirement), Presence.Required, 2000);
        }
    }

    /// <summary>Checks that the lead auditor belongs to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckLeadAuditorAsync(ICollection<ValidationFailure> failures, Guid? userId, CancellationToken cancellationToken) =>
        references.CheckMemberAsync(failures, "lead_auditor_id", userId, cancellationToken);
}

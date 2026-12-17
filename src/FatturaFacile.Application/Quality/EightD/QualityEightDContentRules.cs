// <copyright file="QualityEightDContentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>The rules of the content of an 8D report.</summary>
/// <param name="references">The tenant references.</param>
public sealed class QualityEightDContentRules(NonconformityReferences references)
{
    private const int NotesLength = 4000;

    /// <summary>Checks the shape of the content.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="content">The content.</param>
    /// <param name="title">Whether the title is required.</param>
    public static void Check(ICollection<ValidationFailure> failures, QualityEightDContent content, Presence title)
    {
        ArgumentNullException.ThrowIfNull(content);
        ContractRules.Text(failures, "title", content.Title, title, 190);
        ContractRules.Text(failures, "root_cause_summary", content.RootCauseSummary, Presence.Optional, NotesLength);
        ContractRules.Text(failures, "escape_point", content.EscapePoint, Presence.Optional, NotesLength);
        ContractRules.Text(failures, "implementation_notes", content.ImplementationNotes, Presence.Optional, NotesLength);
        ContractRules.Text(failures, "validation_notes", content.ValidationNotes, Presence.Optional, NotesLength);
        ContractRules.Text(failures, "systemic_notes", content.SystemicNotes, Presence.Optional, NotesLength);
        if (content.TeamMemberIds.Value?.Count > 30)
        {
            ContractRules.Add(failures, "team_member_ids", "The team member ids field must not have more than 30 items.");
        }

        if (content.FiveWhys.Value?.Count > 7)
        {
            ContractRules.Add(failures, "five_whys", "The five whys field must not have more than 7 items.");
        }

        if (content.ProblemDescription.Value?.Values.Any(x => x?.Length > 1000) == true)
        {
            ContractRules.Add(failures, "problem_description", "An answer must not be longer than 1000 characters.");
        }

        if (content.Ishikawa.Value is { } causes && causes.Any(x => !QualityVocabulary.IshikawaCategories.Contains(x.Key, StringComparer.Ordinal) || x.Value.Count > 20))
        {
            ContractRules.Add(failures, "ishikawa", "The selected ishikawa is invalid.");
        }
    }

    /// <summary>Checks that the lead owner and the team belong to the tenant.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckMembersAsync(ICollection<ValidationFailure> failures, QualityEightDContent content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        return CheckMembersCoreAsync(failures, content, cancellationToken);
    }

    private async Task CheckMembersCoreAsync(ICollection<ValidationFailure> failures, QualityEightDContent content, CancellationToken cancellationToken)
    {
        await references.CheckMemberAsync(failures, "lead_owner_id", content.LeadOwnerId.Value, cancellationToken).ConfigureAwait(false);
        foreach (var member in content.TeamMemberIds.Value ?? [])
        {
            await references.CheckMemberAsync(failures, "team_member_ids", member, cancellationToken).ConfigureAwait(false);
        }
    }
}

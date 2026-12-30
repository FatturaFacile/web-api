// <copyright file="GovernanceObligations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The shared rules of the compliance calendar.</summary>
/// <param name="obligations">The obligations.</param>
/// <param name="documents">The documents.</param>
/// <param name="directory">The members.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceObligations(
    IRepository<GovObligation> obligations,
    IRepository<DmsDocument> documents,
    GovernanceDirectory directory,
    GovernanceClock clock,
    IMapper mapper)
{
    /// <summary>Gets an obligation of the company or refuses with 404.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The obligation.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The obligation does not exist.</exception>
    public async Task<GovObligation> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var obligation = await obligations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return obligation is { IsDeleted: false } ? obligation : throw GovernanceErrors.ObligationNotFound();
    }

    /// <summary>Refuses an evidence document that the company does not have.</summary>
    /// <param name="documentId">The document, or null for none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The document does not exist.</exception>
    public async Task EnsureEvidenceAsync(Guid? documentId, CancellationToken cancellationToken)
    {
        if (documentId is { } id && !await documents.AnyAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw GovernanceErrors.UnknownEvidenceDocument();
        }
    }

    /// <summary>Presents obligations with their people and lateness.</summary>
    /// <param name="rows">The obligations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovObligationDto>> PresentAsync(IReadOnlyList<GovObligation> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, cancellationToken);
    }

    /// <summary>Presents one obligation.</summary>
    /// <param name="obligation">The obligation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GovObligationDto> PresentAsync(GovObligation obligation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(obligation);
        return PresentOneAsync(obligation, cancellationToken);
    }

    private async Task<GovObligationDto> PresentOneAsync(GovObligation obligation, CancellationToken cancellationToken) =>
        (await PresentAsync([obligation], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<GovObligationDto>> PresentManyAsync(IReadOnlyList<GovObligation> rows, CancellationToken cancellationToken)
    {
        var people = await directory.ReferencesAsync(rows.SelectMany(r => new[] { r.OwnerId, r.LastCompletedBy }), cancellationToken).ConfigureAwait(false);
        var today = clock.Today;
        return
        [
            .. rows.Select(o =>
            {
                var open = GovObligationStatuses.Open.Contains(o.Status, StringComparer.Ordinal);
                return mapper.Map<GovObligationDto>(o) with
                {
                    Owner = o.OwnerId is { } owner ? people[owner] : null,
                    LastCompletedBy = o.LastCompletedBy is { } completer ? people[completer] : null,
                    IsOverdue = open && o.DueDate < today,
                    IsDueSoon = open && o.DueDate >= today && o.DueDate <= today.AddDays(o.ReminderDays),
                };
            }),
        ];
    }
}

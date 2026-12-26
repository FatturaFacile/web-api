// <copyright file="PartnerDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterData;

/// <summary>Resolves partner summaries, archived partners included, and projects candidates and merge records.</summary>
/// <param name="contacts">The partners.</param>
/// <param name="unfiltered">The partners including the archived ones.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PartnerDirectory(IRepository<Contact> contacts, IPartnerArchive unfiltered, IMapper mapper)
{
    /// <summary>Gets the live partners.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The partners.</returns>
    public Task<IReadOnlyList<Contact>> LiveAsync(CancellationToken cancellationToken) => contacts.ListAsync(predicate: null, cancellationToken);

    /// <summary>Projects candidates with their partners.</summary>
    /// <param name="rows">The candidates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contracts.</returns>
    public Task<IReadOnlyList<DuplicateCandidateDto>> CandidatesAsync(IReadOnlyList<DuplicateCandidate> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return CandidatesCoreAsync(rows, cancellationToken);
    }

    /// <summary>Projects merge records with their partners.</summary>
    /// <param name="rows">The records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contracts.</returns>
    public Task<IReadOnlyList<MergeAuditDto>> AuditsAsync(IReadOnlyList<PartnerMergeAudit> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return AuditsCoreAsync(rows, cancellationToken);
    }

    private DuplicateCandidateDto Candidate(DuplicateCandidate row, Dictionary<Guid, PartnerSummaryDto> partners)
    {
        var dto = mapper.Map<DuplicateCandidateDto>(row);
        return dto with
        {
            ExistingPartner = partners.GetValueOrDefault(row.ExistingPartnerId),
            OtherPartner = row.OtherPartnerId is { } other ? partners.GetValueOrDefault(other) : null,
        };
    }

    private MergeAuditDto Audit(PartnerMergeAudit row, Dictionary<Guid, PartnerSummaryDto> partners)
    {
        var dto = mapper.Map<MergeAuditDto>(row);
        return dto with
        {
            SurvivorPartner = partners.GetValueOrDefault(row.SurvivorPartnerId),
            AbsorbedPartner = partners.GetValueOrDefault(row.AbsorbedPartnerId),
        };
    }

    private async Task<Dictionary<Guid, PartnerSummaryDto>> SummariesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var rows = await unfiltered.ListAsync(wanted, cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(c => c.Id, mapper.Map<PartnerSummaryDto>);
    }

    private async Task<IReadOnlyList<DuplicateCandidateDto>> CandidatesCoreAsync(IReadOnlyList<DuplicateCandidate> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.ExistingPartnerId).Concat(rows.Where(r => r.OtherPartnerId is not null).Select(r => r.OtherPartnerId!.Value));
        var partners = await SummariesAsync(ids, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => Candidate(r, partners))];
    }

    private async Task<IReadOnlyList<MergeAuditDto>> AuditsCoreAsync(IReadOnlyList<PartnerMergeAudit> rows, CancellationToken cancellationToken)
    {
        var ids = rows.SelectMany(r => new[] { r.SurvivorPartnerId, r.AbsorbedPartnerId });
        var partners = await SummariesAsync(ids, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => Audit(r, partners))];
    }
}

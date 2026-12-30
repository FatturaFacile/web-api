// <copyright file="CuRecordViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Adds the recipient to the annual records, ordered by kind and name.</summary>
/// <param name="profiles">The recipients.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CuRecordViews(IRepository<RecipientProfile> profiles, IMapper mapper)
{
    /// <summary>Presents records.</summary>
    /// <param name="records">The records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views with the recipient they belong to.</returns>
    public Task<IReadOnlyList<(CuRecordDto Record, RecipientProfile? Profile)>> PresentAsync(IReadOnlyList<CuAutonomousRecord> records, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(records);
        return PresentCoreAsync(records, cancellationToken);
    }

    private async Task<IReadOnlyList<(CuRecordDto Record, RecipientProfile? Profile)>> PresentCoreAsync(IReadOnlyList<CuAutonomousRecord> records, CancellationToken cancellationToken)
    {
        var ids = records.Select(r => r.RecipientProfileId).ToList();
        var owners = (await profiles.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return
        [
            .. records
                .Select(record =>
                {
                    var owner = owners.GetValueOrDefault(record.RecipientProfileId);
                    var view = mapper.Map<CuRecordDto>(record) with { RecipientName = owner?.DisplayName, TaxCode = owner?.TaxCode };
                    return (Record: view, Profile: owner);
                })
                .OrderBy(r => r.Record.ReturnType, StringComparer.Ordinal)
                .ThenBy(r => r.Record.RecipientName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(r => r.Record.Id),
        ];
    }
}

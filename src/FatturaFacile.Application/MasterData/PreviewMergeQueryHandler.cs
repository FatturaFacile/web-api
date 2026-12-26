// <copyright file="PreviewMergeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="PreviewMergeQuery"/>.</summary>
/// <param name="contacts">The partners.</param>
/// <param name="references">The references.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PreviewMergeQueryHandler(IRepository<Contact> contacts, IPartnerReferenceStore references, IMapper mapper)
    : IRequestHandler<PreviewMergeQuery, IReadOnlyList<MergePreviewPartnerDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MergePreviewPartnerDto>> Handle(PreviewMergeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync([.. request.PartnerIds], cancellationToken);
    }

    private async Task<IReadOnlyList<MergePreviewPartnerDto>> HandleCoreAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        var found = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        if (found.Count != ids.Count)
        {
            throw MdmErrors.PartnerNotFound("partner_ids");
        }

        var counts = await references.CountAsync(ids, cancellationToken).ConfigureAwait(false);
        return [.. ids.Select(id => Preview(found[id], counts))];
    }

    private MergePreviewPartnerDto Preview(Contact contact, IReadOnlyList<PartnerReferenceCount> counts)
    {
        var mine = counts.Where(c => c.PartnerId == contact.Id).ToList();
        var fields = PartnerFields.Read(contact).ToDictionary(p => p.Key, p => PartnerFields.Mask(p.Key, p.Value), StringComparer.Ordinal);
        return new MergePreviewPartnerDto(mapper.Map<PartnerSummaryDto>(contact), fields, PartnerReferenceKinds.Total(mine), PartnerReferenceKinds.ByColumn(mine));
    }
}

// <copyright file="ListChildcareFamilyDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareFamilyDocumentsQuery"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="documents">The documents.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChildcareFamilyDocumentsQueryHandler(
    ChildcareFamilyAccess family,
    IRepository<ChildcareChildDocument> documents,
    IMapper mapper)
    : IRequestHandler<ListChildcareFamilyDocumentsQuery, IReadOnlyList<ChildcareFamilyDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareFamilyDocumentDto>> Handle(ListChildcareFamilyDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareFamilyDocumentDto>> HandleCoreAsync(ListChildcareFamilyDocumentsQuery request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var childIds = (await family.ChildrenAsync(guardian.Id, cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToList();
        var found = await documents.ListAsync(d => childIds.Contains(d.ChildId), cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Select(mapper.Map<ChildcareFamilyDocumentDto>)];
    }
}

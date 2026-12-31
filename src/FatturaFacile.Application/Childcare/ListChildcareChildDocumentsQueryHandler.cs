// <copyright file="ListChildcareChildDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareChildDocumentsQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="documents">The documents.</param>
/// <param name="protector">The field protection.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChildcareChildDocumentsQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareChildDocument> documents,
    ISecretProtector protector,
    IMapper mapper)
    : IRequestHandler<ListChildcareChildDocumentsQuery, IReadOnlyList<ChildcareChildDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareChildDocumentDto>> Handle(ListChildcareChildDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareChildDocumentDto>> HandleCoreAsync(ListChildcareChildDocumentsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        var found = await documents.ListAsync(d => d.ChildId == request.ChildId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Select(d => mapper.Map<ChildcareChildDocumentDto>(d) with
            {
                SignedName = d.SignedNameProtected is null ? null : protector.Unprotect(d.SignedNameProtected),
            }),
        ];
    }
}

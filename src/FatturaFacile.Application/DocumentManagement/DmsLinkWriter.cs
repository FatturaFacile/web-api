// <copyright file="DmsLinkWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks and stores the links of a document.</summary>
/// <param name="links">The links.</param>
/// <param name="targets">The records a document can be linked to.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DmsLinkWriter(IRepository<DmsDocumentLink> links, DmsLinkTargets targets, IUnitOfWork unitOfWork)
{
    /// <summary>Checks that the type and the record of a link exist.</summary>
    /// <param name="link">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the record is called.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The type is unknown or the record does not exist.</exception>
    public Task<string> RequireAsync(DmsLinkRequest link, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return targets.RequireAsync(link.Type, link.Id, cancellationToken);
    }

    /// <summary>Links a document to a record and saves.</summary>
    /// <param name="documentId">The document.</param>
    /// <param name="link">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored link.</returns>
    public Task<DmsLinkDto> AttachAsync(Guid documentId, DmsLinkRequest link, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return AttachCoreAsync(documentId, link, cancellationToken);
    }

    private async Task<DmsLinkDto> AttachCoreAsync(Guid documentId, DmsLinkRequest link, CancellationToken cancellationToken)
    {
        var row = new DmsDocumentLink { DocumentId = documentId, LinkableType = link.Type, LinkableId = link.Id };
        await links.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DmsLinkDto(row.Id.ToString("D"), row.LinkableType, row.LinkableId.ToString("D"));
    }
}

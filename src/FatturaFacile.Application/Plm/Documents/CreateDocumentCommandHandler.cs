// <copyright file="CreateDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Creates a draft document with its first version.</summary>
/// <param name="documents">The documents.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="vault">The vault.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class CreateDocumentCommandHandler(IRepository<TechnicalDocument> documents, IRepository<ItemRevision> revisions, DocumentVault vault, DocumentReader reader, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateDocumentCommand, DocumentDto>
{
    /// <inheritdoc/>
    public Task<DocumentDto> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDto> HandleCoreAsync(CreateDocumentCommand request, CancellationToken cancellationToken)
    {
        var itemId = request.MfgItemId.Value!.Value;
        if (request.RevisionId.Value is { } revisionId)
        {
            var revision = await revisions.GetByIdAsync(revisionId, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
            if (!string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
            {
                throw PlmErrors.DocumentRevisionLocked();
            }

            if (revision.ItemId != itemId)
            {
                throw PlmErrors.DocumentRevisionItemMismatch();
            }
        }

        var code = request.Code.Value!;
        if (await documents.AnyAsync(d => d.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.DocumentCodeTaken(code);
        }

        var document = new TechnicalDocument
        {
            ItemId = itemId,
            RevisionId = request.RevisionId.Value,
            Code = code,
            Title = request.Title.Value!,
            Category = request.Category.Value!,
            Description = request.Description.Value,
        };
        DocumentTrail.Append(document, "created", currentUser.UserId, clock.UtcNow);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await vault.AddAsync(document, request.File!, request.ChangeNote.Value, cancellationToken).ConfigureAwait(false);
        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(document, cancellationToken).ConfigureAwait(false);
    }
}

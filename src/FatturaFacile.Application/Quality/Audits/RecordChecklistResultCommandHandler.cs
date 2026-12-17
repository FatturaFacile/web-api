// <copyright file="RecordChecklistResultCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="RecordChecklistResultCommand"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="items">The checklist items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordChecklistResultCommandHandler(AuditBook book, IRepository<QualityAuditChecklistItem> items, IUnitOfWork unitOfWork) : IRequestHandler<RecordChecklistResultCommand, AuditChecklistItemDto>
{
    /// <inheritdoc/>
    public Task<AuditChecklistItemDto> Handle(RecordChecklistResultCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditChecklistItemDto> HandleCoreAsync(RecordChecklistResultCommand request, CancellationToken cancellationToken)
    {

        var audit = await book.RequireAsync(request.AuditId, cancellationToken).ConfigureAwait(false);
        var item = await book.RequireItemAsync(audit.Id, request.ItemId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(audit.Status, QualityVocabulary.InProgress, StringComparison.Ordinal))
        {
            throw QualityErrors.AuditResultsNotOpen();
        }

        item.Result = request.Result.Value!;
        item.Notes = request.Notes.Value ?? item.Notes;
        items.Update(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(item);
    }
}

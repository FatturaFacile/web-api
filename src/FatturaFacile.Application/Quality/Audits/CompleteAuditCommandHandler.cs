// <copyright file="CompleteAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="CompleteAuditCommand"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="items">The checklist items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteAuditCommandHandler(AuditBook book, IRepository<QualityAuditChecklistItem> items, IUnitOfWork unitOfWork) : IRequestHandler<CompleteAuditCommand, AuditDto>
{
    /// <inheritdoc/>
    public Task<AuditDto> Handle(CompleteAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditDto> HandleCoreAsync(CompleteAuditCommand request, CancellationToken cancellationToken)
    {

        var audit = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var pending = await items.CountAsync(i => i.AuditId == audit.Id && i.Result == QualityVocabulary.Pending, cancellationToken).ConfigureAwait(false);
        if (pending > 0)
        {
            throw QualityErrors.AuditChecklistPending(pending);
        }

        await book.MoveAsync(audit, [QualityVocabulary.InProgress], QualityVocabulary.Completed, "QMS_AUDIT_COMPLETED", cancellationToken).ConfigureAwait(false);
        audit.Summary = request.Summary.Value;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}

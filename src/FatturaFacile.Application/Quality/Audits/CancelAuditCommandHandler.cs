// <copyright file="CancelAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="CancelAuditCommand"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelAuditCommandHandler(AuditBook book, IUnitOfWork unitOfWork) : IRequestHandler<CancelAuditCommand, AuditDto>
{
    /// <inheritdoc/>
    public Task<AuditDto> Handle(CancelAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditDto> HandleCoreAsync(CancelAuditCommand request, CancellationToken cancellationToken)
    {

        var audit = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await book.MoveAsync(audit, [QualityVocabulary.Planned, QualityVocabulary.InProgress], QualityVocabulary.Cancelled, "QMS_AUDIT_CANCELLED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}

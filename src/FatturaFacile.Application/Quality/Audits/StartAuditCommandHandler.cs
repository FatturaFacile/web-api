// <copyright file="StartAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="StartAuditCommand"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="records">The calendar.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartAuditCommandHandler(AuditBook book, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<StartAuditCommand, AuditDto>
{
    /// <inheritdoc/>
    public Task<AuditDto> Handle(StartAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditDto> HandleCoreAsync(StartAuditCommand request, CancellationToken cancellationToken)
    {

        var audit = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await book.MoveAsync(audit, [QualityVocabulary.Planned], QualityVocabulary.InProgress, "QMS_AUDIT_STARTED", cancellationToken).ConfigureAwait(false);
        audit.PerformedDate = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}

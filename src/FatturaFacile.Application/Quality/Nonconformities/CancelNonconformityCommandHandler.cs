// <copyright file="CancelNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Cancels a non-conformity that is still open.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelNonconformityCommandHandler(NonconformityBook book, IUnitOfWork unitOfWork) : IRequestHandler<CancelNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(CancelNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(CancelNonconformityCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        record.ClosureNotes = request.Reason.Value;
        record.ClosedAt = book.UtcNow;
        await book.Journal.MoveAsync(record, QualityVocabulary.Cancelled, "QMS_NONCONFORMITY_CANCELLED", notes: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}

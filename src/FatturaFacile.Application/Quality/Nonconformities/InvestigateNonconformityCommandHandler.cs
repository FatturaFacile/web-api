// <copyright file="InvestigateNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Starts the investigation of an open non-conformity.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InvestigateNonconformityCommandHandler(NonconformityBook book, IUnitOfWork unitOfWork) : IRequestHandler<InvestigateNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(InvestigateNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(InvestigateNonconformityCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(record.Status, QualityVocabulary.Open, StringComparison.Ordinal))
        {
            throw QualityErrors.StatusExpected(record.Status, QualityVocabulary.Open);
        }

        record.OwnerId = request.OwnerId.Value ?? record.OwnerId;
        await book.Journal.MoveAsync(record, QualityVocabulary.Investigating, "QMS_NONCONFORMITY_INVESTIGATING", notes: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}

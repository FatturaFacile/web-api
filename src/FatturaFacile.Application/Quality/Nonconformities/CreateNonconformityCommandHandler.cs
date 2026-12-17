// <copyright file="CreateNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Raises a non-conformity numbered NC-yyyy-0001 per company and year.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateNonconformityCommandHandler(NonconformityBook book, IUnitOfWork unitOfWork) : IRequestHandler<CreateNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(CreateNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(CreateNonconformityCommand request, CancellationToken cancellationToken)
    {
        var source = request.Source.Value!;
        if (request.MfgNonConformanceId.Value is not null)
        {
            // The manufacturing non-conformances are not ported: a reference cannot exist yet.
            throw string.Equals(source, QualityVocabulary.Manufacturing, StringComparison.Ordinal)
                ? QualityErrors.MfgReferenceNotFound()
                : QualityErrors.MfgReferenceSource();
        }

        var today = await book.TodayAsync(cancellationToken).ConfigureAwait(false);
        var record = new QualityNonconformity
        {
            Source = source,
            DetectedAt = request.DetectedAt.Value ?? today,
            DetectedBy = book.UserId,
        };
        _ = NonconformityChanges.Apply(record, request);
        await book.RegisterAsync(record, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}

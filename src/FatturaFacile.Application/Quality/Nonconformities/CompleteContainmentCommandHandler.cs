// <copyright file="CompleteContainmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Records that the immediate containment was carried out.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="records">The non-conformity records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteContainmentCommandHandler(NonconformityBook book, IRepository<QualityNonconformity> records, IUnitOfWork unitOfWork) : IRequestHandler<CompleteContainmentCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(CompleteContainmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(CompleteContainmentCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(record.ContainmentAction) && string.IsNullOrWhiteSpace(record.ContainmentType))
        {
            throw QualityErrors.ContainmentMissing();
        }

        record.ContainmentCompletedAt = book.UtcNow;
        records.Update(record);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = record.ContainmentType };
        await book.Journal.LogAsync(record, "containment_completed", record.ContainmentType is null ? null : details, from: null, to: null, cancellationToken).ConfigureAwait(false);
        await book.Journal.AuditAsync("QMS_NONCONFORMITY_CONTAINED", record, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}

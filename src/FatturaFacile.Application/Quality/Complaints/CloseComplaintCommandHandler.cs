// <copyright file="CloseComplaintCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="CloseComplaintCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="records">The non-conformity book, used for the clock and the current user.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseComplaintCommandHandler(ComplaintBook book, NonconformityBook records, IRepository<QualityNonconformity> nonconformities, IUnitOfWork unitOfWork) : IRequestHandler<CloseComplaintCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(CloseComplaintCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(CloseComplaintCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, [QualityVocabulary.Replied], cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(complaint.RootCause))
        {
            throw QualityErrors.ComplaintRootCauseRequired();
        }

        if (complaint.NonconformityId is { } linked
            && await nonconformities.GetByIdAsync(linked, cancellationToken).ConfigureAwait(false) is { } record
            && QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal))
        {
            throw QualityErrors.ComplaintNonconformityOpen();
        }

        complaint.Status = QualityVocabulary.Closed;
        complaint.ClosureNotes = request.ClosureNotes.Value;
        complaint.ClosedAt = records.UtcNow;
        complaint.ClosedBy = records.UserId;
        await book.RecordAsync(complaint, "QMS_COMPLAINT_CLOSED", details: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

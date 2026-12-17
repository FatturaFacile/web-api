// <copyright file="RejectComplaintCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="RejectComplaintCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="records">The non-conformity book, used for the clock and the current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectComplaintCommandHandler(ComplaintBook book, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<RejectComplaintCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(RejectComplaintCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(RejectComplaintCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, [QualityVocabulary.Received, QualityVocabulary.Investigating], cancellationToken).ConfigureAwait(false);
        complaint.Status = QualityVocabulary.Rejected;
        complaint.ClosureNotes = request.Reason.Value;
        complaint.ClosedAt = records.UtcNow;
        complaint.ClosedBy = records.UserId;
        await book.RecordAsync(complaint, "QMS_COMPLAINT_REJECTED", details: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

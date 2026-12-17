// <copyright file="ReplyComplaintCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="ReplyComplaintCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="records">The non-conformity book, used for the clock and the current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReplyComplaintCommandHandler(ComplaintBook book, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<ReplyComplaintCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(ReplyComplaintCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(ReplyComplaintCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, [QualityVocabulary.Investigating, QualityVocabulary.Replied], cancellationToken).ConfigureAwait(false);
        complaint.Status = QualityVocabulary.Replied;
        complaint.ReplyText = request.ReplyText.Value;
        complaint.RepliedAt = records.UtcNow;
        complaint.RepliedBy = records.UserId;
        await book.RecordAsync(complaint, "QMS_COMPLAINT_REPLIED", details: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

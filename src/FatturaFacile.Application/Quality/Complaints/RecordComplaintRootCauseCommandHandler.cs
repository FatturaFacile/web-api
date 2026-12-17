// <copyright file="RecordComplaintRootCauseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="RecordComplaintRootCauseCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordComplaintRootCauseCommandHandler(ComplaintBook book, IUnitOfWork unitOfWork) : IRequestHandler<RecordComplaintRootCauseCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(RecordComplaintRootCauseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(RecordComplaintRootCauseCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, [QualityVocabulary.Investigating, QualityVocabulary.Replied], cancellationToken).ConfigureAwait(false);
        complaint.RootCause = request.RootCause.Value;
        await book.RecordAsync(complaint, "QMS_COMPLAINT_ROOT_CAUSE_RECORDED", details: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

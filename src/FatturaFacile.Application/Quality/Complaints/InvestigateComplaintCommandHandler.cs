// <copyright file="InvestigateComplaintCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="InvestigateComplaintCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InvestigateComplaintCommandHandler(ComplaintBook book, IUnitOfWork unitOfWork) : IRequestHandler<InvestigateComplaintCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(InvestigateComplaintCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(InvestigateComplaintCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, [QualityVocabulary.Received], cancellationToken).ConfigureAwait(false);
        complaint.Status = QualityVocabulary.Investigating;
        complaint.OwnerId = request.OwnerId.Value ?? complaint.OwnerId;
        await book.RecordAsync(complaint, "QMS_COMPLAINT_INVESTIGATING", details: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

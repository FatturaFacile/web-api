// <copyright file="UpdateComplaintCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="UpdateComplaintCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="complaints">The complaints.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateComplaintCommandHandler(ComplaintBook book, IRepository<QualityComplaint> complaints, IUnitOfWork unitOfWork) : IRequestHandler<UpdateComplaintCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(UpdateComplaintCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(UpdateComplaintCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, QualityVocabulary.OpenComplaintStatuses, cancellationToken).ConfigureAwait(false);
        complaint.CustomerName = request.CustomerName.HasValue ? request.CustomerName.Value! : complaint.CustomerName;
        complaint.ContactId = request.ContactId.HasValue ? request.ContactId.Value : complaint.ContactId;
        complaint.ReceivedAt = request.ReceivedAt.HasValue ? request.ReceivedAt.Value!.Value : complaint.ReceivedAt;
        complaint.Channel = request.Channel.HasValue ? request.Channel.Value! : complaint.Channel;
        complaint.Reference = request.Reference.HasValue ? request.Reference.Value : complaint.Reference;
        complaint.ProductDescription = request.ProductDescription.HasValue ? request.ProductDescription.Value : complaint.ProductDescription;
        complaint.Description = request.Description.HasValue ? request.Description.Value! : complaint.Description;
        complaint.Severity = request.Severity.HasValue ? request.Severity.Value! : complaint.Severity;
        complaint.OwnerId = request.OwnerId.HasValue ? request.OwnerId.Value : complaint.OwnerId;
        complaints.Update(complaint);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

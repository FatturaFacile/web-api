// <copyright file="CreateComplaintCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="CreateComplaintCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="complaints">The complaints.</param>
/// <param name="records">The non-conformity book, used for the company date.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateComplaintCommandHandler(ComplaintBook book, IRepository<QualityComplaint> complaints, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<CreateComplaintCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(CreateComplaintCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(CreateComplaintCommand request, CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "CMP-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await complaints.ListAsync(c => c.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var complaint = new QualityComplaint
        {
            Number = ReturnsNumbering.Following(stem, used.Select(c => c.Number)),
            CustomerName = request.CustomerName.Value!,
            ContactId = request.ContactId.Value,
            ReceivedAt = request.ReceivedAt.Value ?? today,
            Channel = request.Channel.Value ?? QualityVocabulary.EmailChannel,
            Reference = request.Reference.Value,
            ProductDescription = request.ProductDescription.Value,
            Description = request.Description.Value!,
            Severity = request.Severity.Value ?? QualityVocabulary.Minor,
            OwnerId = request.OwnerId.Value,
        };
        await complaints.AddAsync(complaint, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["severity"] = complaint.Severity };
        await book.AuditAsync(complaint, "QMS_COMPLAINT_RECEIVED", details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

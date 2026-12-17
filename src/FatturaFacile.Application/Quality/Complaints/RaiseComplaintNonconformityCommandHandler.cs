// <copyright file="RaiseComplaintNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="RaiseComplaintNonconformityCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="records">The non-conformity book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RaiseComplaintNonconformityCommandHandler(ComplaintBook book, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<RaiseComplaintNonconformityCommand, ComplaintDto>
{
    private const int TitleLength = 190;

    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(RaiseComplaintNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(RaiseComplaintNonconformityCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, QualityVocabulary.OpenComplaintStatuses, cancellationToken).ConfigureAwait(false);
        if (complaint.NonconformityId is not null)
        {
            throw QualityErrors.ComplaintAlreadyLinked();
        }

        var title = request.TitleTemplate
            .Replace(":number", complaint.Number, StringComparison.Ordinal)
            .Replace(":customer", complaint.CustomerName, StringComparison.Ordinal);
        var record = new QualityNonconformity
        {
            Title = title.Length <= TitleLength ? title : title[..TitleLength],
            Description = complaint.Description,
            Source = QualityVocabulary.CustomerComplaint,
            Severity = complaint.Severity,
            ContactId = complaint.ContactId,
            OwnerId = complaint.OwnerId,
            DetectedAt = await records.TodayAsync(cancellationToken).ConfigureAwait(false),
            DetectedBy = records.UserId,
        };
        await records.RegisterAsync(record, cancellationToken).ConfigureAwait(false);
        complaint.NonconformityId = record.Id;
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["nonconformity_id"] = record.Id };
        await book.RecordAsync(complaint, "QMS_COMPLAINT_NONCONFORMITY_RAISED", details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

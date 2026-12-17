// <copyright file="LinkComplaintCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="LinkComplaintCommand"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="actions">The actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LinkComplaintCommandHandler(ComplaintBook book, IRepository<QualityCapaAction> actions, IUnitOfWork unitOfWork) : IRequestHandler<LinkComplaintCommand, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(LinkComplaintCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(LinkComplaintCommand request, CancellationToken cancellationToken)
    {
        var complaint = await book.RequireStatusAsync(request.Id, QualityVocabulary.OpenComplaintStatuses, cancellationToken).ConfigureAwait(false);
        var nonconformityId = request.NonconformityId.Value ?? complaint.NonconformityId;
        if (request.CapaActionId.Value is { } actionId)
        {
            var action = await actions.GetByIdAsync(actionId, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.ActionNotFound();
            if (nonconformityId is not null && action.NonconformityId is not null && action.NonconformityId != nonconformityId)
            {
                throw QualityErrors.ComplaintActionOfOtherNonconformity();
            }

            complaint.CapaActionId = actionId;
        }

        complaint.NonconformityId = nonconformityId;
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["nonconformity_id"] = complaint.NonconformityId, ["capa_action_id"] = complaint.CapaActionId };
        await book.RecordAsync(complaint, "QMS_COMPLAINT_LINKED", details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(complaint);
    }
}

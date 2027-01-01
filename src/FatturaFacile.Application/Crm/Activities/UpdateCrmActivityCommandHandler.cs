// <copyright file="UpdateCrmActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="UpdateCrmActivityCommand"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCrmActivityCommandHandler(
    IRepository<CrmActivity> activities,
    CrmReferences references,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateCrmActivityCommand, CrmActivityDto>
{
    /// <inheritdoc/>
    public Task<CrmActivityDto> Handle(UpdateCrmActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmActivityDto> HandleCoreAsync(UpdateCrmActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await activities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmActivity), request.Id);
        if (string.Equals(activity.Status, CrmActivityStatuses.Completed, StringComparison.Ordinal))
        {
            throw new ConflictException("crm_activity_completed", "A completed activity cannot be changed.");
        }

        await references.EnsureMemberAsync(request.AssignedUserId.Value, "assigned_user_id", cancellationToken).ConfigureAwait(false);
        activity.Subject = request.Subject.Value ?? activity.Subject;
        activity.Priority = request.Priority.Value ?? activity.Priority;
        activity.DueDate = request.DueDate.Or(activity.DueDate);
        activity.AssignedUserId = request.AssignedUserId.Or(activity.AssignedUserId);
        activity.Notes = request.Notes.Or(activity.Notes);
        activity.Location = request.Location.Or(activity.Location);
        activity.DurationMinutes = request.DurationMinutes.Or(activity.DurationMinutes);
        activity.Status = request.Status.Value ?? activity.Status;
        if (request.ReminderAt.HasValue)
        {
            activity.ReminderAt = request.ReminderAt.Value;
            activity.ReminderSentAt = null;
        }

        activities.Update(activity);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CrmActivityDto>(activity);
    }
}

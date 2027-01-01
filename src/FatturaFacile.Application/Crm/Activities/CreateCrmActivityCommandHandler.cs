// <copyright file="CreateCrmActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="CreateCrmActivityCommand"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="references">The references.</param>
/// <param name="touch">The touch.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCrmActivityCommandHandler(
    IRepository<CrmActivity> activities,
    CrmReferences references,
    CrmActivityTouch touch,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateCrmActivityCommand, CrmActivityDto>
{
    /// <inheritdoc/>
    public Task<CrmActivityDto> Handle(CreateCrmActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmActivityDto> HandleCoreAsync(CreateCrmActivityCommand request, CancellationToken cancellationToken)
    {
        await references.EnsureMemberAsync(request.AssignedUserId, "assigned_user_id", cancellationToken).ConfigureAwait(false);
        if (request.RelatedType is { } type && request.RelatedId is { } relatedId)
        {
            await references.EnsureRelatedAsync(type, relatedId, cancellationToken).ConfigureAwait(false);
        }

        var activity = new CrmActivity
        {
            Subject = request.Subject!,
            Type = request.Type!,
            Priority = request.Priority ?? CrmActivityPriorities.Medium,
            DueDate = request.DueDate,
            ReminderAt = request.ReminderAt,
            AssignedUserId = request.AssignedUserId ?? references.ActorId,
            CreatedByUserId = references.ActorId,
            RelatedType = request.RelatedType,
            RelatedId = request.RelatedId,
            DurationMinutes = request.DurationMinutes,
            Location = request.Location,
            Notes = request.Notes,
        };
        await activities.AddAsync(activity, cancellationToken).ConfigureAwait(false);
        await touch.ApplyAsync(activity, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CrmActivityDto>(activity);
    }
}

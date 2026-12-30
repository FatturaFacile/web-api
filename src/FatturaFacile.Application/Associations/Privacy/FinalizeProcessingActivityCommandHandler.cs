// <copyright file="FinalizeProcessingActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="FinalizeProcessingActivityCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="activities">The processing activities.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class FinalizeProcessingActivityCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProcessingActivity> activities,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider timeProvider)
    : IRequestHandler<FinalizeProcessingActivityCommand, ProcessingActivityDto>
{
    /// <inheritdoc/>
    public Task<ProcessingActivityDto> Handle(FinalizeProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcessingActivityDto> HandleCoreAsync(FinalizeProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var activity = await ProcessingActivityLookup.RequireAsync(activities, request.Id, cancellationToken).ConfigureAwait(false);
        ProcessingActivityLookup.RequireDraft(activity);
        var replaced = await activities
            .ListAsync(a => a.FamilyId == activity.FamilyId && a.Status == AssociationProcessingActivity.FinalStatus, cancellationToken)
            .ConfigureAwait(false);
        foreach (var listed in replaced)
        {
            // Loaded tracked: the status guards against concurrent changes, so its stored value must be known on save
            var previous = await activities.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false) ?? listed;
            previous.Status = AssociationProcessingActivity.SupersededStatus;
        }

        activity.Status = AssociationProcessingActivity.FinalStatus;
        activity.FinalizedAt = timeProvider.GetUtcNow().UtcDateTime;
        activities.Update(activity);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProcessingActivityDto>(activity);
    }
}

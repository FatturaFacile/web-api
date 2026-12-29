// <copyright file="UpdateProcessingActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="UpdateProcessingActivityCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="activities">The processing activities.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateProcessingActivityCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProcessingActivity> activities,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateProcessingActivityCommand, ProcessingActivityDto>
{
    /// <inheritdoc/>
    public Task<ProcessingActivityDto> Handle(UpdateProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcessingActivityDto> HandleCoreAsync(UpdateProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var activity = await ProcessingActivityLookup.RequireAsync(activities, request.Id, cancellationToken).ConfigureAwait(false);
        ProcessingActivityLookup.RequireDraft(activity);
        request.Fields.ApplyTo(activity);
        activities.Update(activity);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProcessingActivityDto>(activity);
    }
}

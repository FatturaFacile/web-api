// <copyright file="CreateProcessingActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="CreateProcessingActivityCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="activities">The processing activities.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateProcessingActivityCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProcessingActivity> activities,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateProcessingActivityCommand, ProcessingActivityDto>
{
    /// <inheritdoc/>
    public Task<ProcessingActivityDto> Handle(CreateProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcessingActivityDto> HandleCoreAsync(CreateProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var activity = new AssociationProcessingActivity { FamilyId = Guid.CreateVersion7() };
        request.Fields.ApplyTo(activity);
        await activities.AddAsync(activity, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProcessingActivityDto>(activity);
    }
}

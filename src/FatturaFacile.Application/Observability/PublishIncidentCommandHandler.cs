// <copyright file="PublishIncidentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="PublishIncidentCommand"/>.</summary>
/// <param name="incidents">The incidents.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="cache">The status page cache.</param>
public sealed class PublishIncidentCommandHandler(IRepository<AlertIncident> incidents, IUnitOfWork unitOfWork, IMapper mapper, PublicStatusCache cache)
    : IRequestHandler<PublishIncidentCommand, AlertIncidentDto>
{
    /// <inheritdoc/>
    public Task<AlertIncidentDto> Handle(PublishIncidentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AlertIncidentDto> HandleCoreAsync(PublishIncidentCommand request, CancellationToken cancellationToken)
    {
        var incident = await incidents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Incident", request.Id);
        if (request.Public == true && incident.TenantId is not null)
        {
            throw new ConflictException("incident_not_publishable", "An incident of a single company cannot be shown on the public status page.");
        }

        incident.IsPublic = request.Public == true;
        incident.PublicTitle = request.Title;
        incident.PublicMessage = request.Message;
        incidents.Update(incident);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        cache.Clear();
        return mapper.Map<AlertIncidentDto>(incident);
    }
}

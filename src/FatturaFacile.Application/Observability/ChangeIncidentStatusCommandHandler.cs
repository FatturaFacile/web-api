// <copyright file="ChangeIncidentStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="ChangeIncidentStatusCommand"/>.</summary>
/// <param name="incidents">The incidents.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="user">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="cache">The status page cache.</param>
public sealed class ChangeIncidentStatusCommandHandler(IRepository<AlertIncident> incidents, IUnitOfWork unitOfWork, ICurrentUserService user, IDateTimeProvider clock, PublicStatusCache cache)
    : IRequestHandler<ChangeIncidentStatusCommand>
{
    /// <inheritdoc/>
    public Task Handle(ChangeIncidentStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(ChangeIncidentStatusCommand request, CancellationToken cancellationToken)
    {
        var incident = await incidents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Incident", request.Id);
        var acknowledging = string.Equals(request.Status, IncidentStatuses.Acknowledged, StringComparison.Ordinal);
        var allowed = acknowledging ? IncidentStatuses.Open : incident.Status;
        if (string.Equals(incident.Status, IncidentStatuses.Resolved, StringComparison.Ordinal) || !string.Equals(incident.Status, allowed, StringComparison.Ordinal))
        {
            throw new ConflictException("incident_transition", "The state of the incident does not allow this change.");
        }

        if (acknowledging)
        {
            incident.Status = IncidentStatuses.Acknowledged;
            incident.AcknowledgedAt = clock.UtcNow;
            incident.AcknowledgedBy = user.Email;
        }
        else
        {
            incident.Status = IncidentStatuses.Resolved;
            incident.ResolvedAt = clock.UtcNow;
        }

        incidents.Update(incident);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        cache.Clear();
    }
}

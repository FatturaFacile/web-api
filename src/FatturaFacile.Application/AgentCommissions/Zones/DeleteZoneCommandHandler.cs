// <copyright file="DeleteZoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Handles <see cref="DeleteZoneCommand"/>.
/// </summary>
/// <param name="catalogue">The zones.</param>
/// <param name="zones">The zone repository.</param>
/// <param name="rules">The commission rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteZoneCommandHandler(
    ZoneCatalogue catalogue,
    IRepository<CommissionZone> zones,
    IRepository<CommissionRule> rules,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteZoneCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteZoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var zone = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        foreach (var rule in await rules.ListAsync(r => r.ZoneId == id, cancellationToken).ConfigureAwait(false))
        {
            rule.ZoneId = null;
            rule.IsActive = false;
            rules.Update(rule);
        }

        zones.Remove(zone);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

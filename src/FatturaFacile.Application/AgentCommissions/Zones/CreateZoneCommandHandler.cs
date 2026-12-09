// <copyright file="CreateZoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Handles <see cref="CreateZoneCommand"/>.
/// </summary>
/// <param name="catalogue">The zones.</param>
/// <param name="zones">The zone repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateZoneCommandHandler(ZoneCatalogue catalogue, IRepository<CommissionZone> zones, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateZoneCommand, ZoneDto>
{
    /// <inheritdoc/>
    public Task<ZoneDto> Handle(CreateZoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ZoneDto> HandleCoreAsync(CreateZoneCommand command, CancellationToken cancellationToken)
    {
        var code = command.Code.Value!;
        await catalogue.RequireFreeCodeAsync(code, except: null, cancellationToken).ConfigureAwait(false);
        var zone = new CommissionZone(code, command.Name.Value!);
        command.ApplyTo(zone);
        await zones.AddAsync(zone, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ZoneDto.From(zone);
    }
}

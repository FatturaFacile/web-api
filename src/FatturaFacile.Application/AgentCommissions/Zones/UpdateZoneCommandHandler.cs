// <copyright file="UpdateZoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Handles <see cref="UpdateZoneCommand"/>.
/// </summary>
/// <param name="catalogue">The zones.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateZoneCommandHandler(ZoneCatalogue catalogue, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateZoneCommand, ZoneDto>
{
    /// <inheritdoc/>
    public Task<ZoneDto> Handle(UpdateZoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ZoneDto> HandleCoreAsync(UpdateZoneCommand command, CancellationToken cancellationToken)
    {
        var zone = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (command.Code.Value is { } code)
        {
            await catalogue.RequireFreeCodeAsync(code, zone.Id, cancellationToken).ConfigureAwait(false);
        }

        command.ApplyTo(zone);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ZoneDto.From(zone);
    }
}

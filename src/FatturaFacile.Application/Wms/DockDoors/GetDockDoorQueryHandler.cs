// <copyright file="GetDockDoorQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Handles <see cref="GetDockDoorQuery"/>.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="reader">The door presenter.</param>
public sealed class GetDockDoorQueryHandler(IRepository<DockDoor> doors, DockDoorReader reader)
    : IRequestHandler<GetDockDoorQuery, DockDoorDto>
{
    /// <inheritdoc/>
    public Task<DockDoorDto> Handle(GetDockDoorQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DockDoorDto> HandleCoreAsync(GetDockDoorQuery request, CancellationToken cancellationToken)
    {
        var door = await doors.GetByIdAsync(request.DockDoorId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockDoorNotFound();
        return (await reader.PresentAsync([door], cancellationToken).ConfigureAwait(false))[0];
    }
}

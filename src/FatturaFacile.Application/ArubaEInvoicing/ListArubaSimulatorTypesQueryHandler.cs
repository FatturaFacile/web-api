// <copyright file="ListArubaSimulatorTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaSimulatorTypesQuery"/>.</summary>
public sealed class ListArubaSimulatorTypesQueryHandler : IRequestHandler<ListArubaSimulatorTypesQuery, ArubaSimulatorTypesDto>
{
    /// <inheritdoc/>
    public Task<ArubaSimulatorTypesDto> Handle(ListArubaSimulatorTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new ArubaSimulatorTypesDto(ArubaNotificationTypes.Simulable));
    }
}

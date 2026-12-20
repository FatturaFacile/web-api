// <copyright file="GetArubaTransmissionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaTransmissionQuery"/>.</summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetArubaTransmissionQueryHandler(ArubaTransmissionFinder finder, ArubaTransmissionPresenter presenter)
    : IRequestHandler<GetArubaTransmissionQuery, ArubaTransmissionDto>
{
    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(GetArubaTransmissionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaTransmissionDto> HandleCoreAsync(GetArubaTransmissionQuery request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, request.Direction, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(transmission, request.WithXml, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="RefreshArubaTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="RefreshArubaTransmissionCommand"/>: an invoice that Aruba does not know is returned as it is.</summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="refresher">The refresher.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshArubaTransmissionCommandHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaTransmission> transmissions,
    ArubaTransmissionRefresher refresher,
    ArubaTransmissionPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshArubaTransmissionCommand, ArubaTransmissionDto>
{
    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(RefreshArubaTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaTransmissionDto> HandleCoreAsync(RefreshArubaTransmissionCommand request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, request.Direction, cancellationToken).ConfigureAwait(false);
        await refresher.RefreshAsync(transmission, cancellationToken).ConfigureAwait(false);
        transmissions.Update(transmission);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(transmission, request.WithXml, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="GetFiscalDeviceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="GetFiscalDeviceQuery"/>.</summary>
/// <param name="devices">The devices.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetFiscalDeviceQueryHandler(IRepository<FiscalPrinterDevice> devices, FiscalDevicePresenter presenter) : IRequestHandler<GetFiscalDeviceQuery, FiscalDeviceDto>
{
    /// <inheritdoc/>
    public Task<FiscalDeviceDto> Handle(GetFiscalDeviceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalDeviceDto> HandleCoreAsync(GetFiscalDeviceQuery request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), request.Id);
        return presenter.Present(device);
    }
}

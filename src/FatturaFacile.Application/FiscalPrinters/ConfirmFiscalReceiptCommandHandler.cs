// <copyright file="ConfirmFiscalReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="ConfirmFiscalReceiptCommand"/>.</summary>
/// <param name="issuer">The issuer.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ConfirmFiscalReceiptCommandHandler(FiscalReceiptIssuer issuer, FiscalReceiptPresenter presenter) : IRequestHandler<ConfirmFiscalReceiptCommand, FiscalReceiptDto>
{
    /// <inheritdoc/>
    public Task<FiscalReceiptDto> Handle(ConfirmFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalReceiptDto> HandleCoreAsync(ConfirmFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        var emission = await issuer.ConfirmAsync(request.Id, request.RawDeviceResponse!, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(emission, cancellationToken).ConfigureAwait(false);
    }
}

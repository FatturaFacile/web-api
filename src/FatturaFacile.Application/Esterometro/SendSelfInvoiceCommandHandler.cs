// <copyright file="SendSelfInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="SendSelfInvoiceCommand"/>.</summary>
/// <param name="finder">The finder.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="presenter">The presenter.</param>
public sealed class SendSelfInvoiceCommandHandler(SelfInvoiceFinder finder, SelfInvoiceDispatcher dispatcher, SelfInvoicePresenter presenter)
    : IRequestHandler<SendSelfInvoiceCommand, SelfInvoiceDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(SendSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(SendSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await dispatcher.DispatchAsync(invoice, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, request.IncludeXml, cancellationToken).ConfigureAwait(false);
    }
}

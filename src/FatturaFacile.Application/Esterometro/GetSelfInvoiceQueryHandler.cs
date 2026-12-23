// <copyright file="GetSelfInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="GetSelfInvoiceQuery"/>.</summary>
/// <param name="finder">The finder.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetSelfInvoiceQueryHandler(SelfInvoiceFinder finder, SelfInvoicePresenter presenter) : IRequestHandler<GetSelfInvoiceQuery, SelfInvoiceDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(GetSelfInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(GetSelfInvoiceQuery request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, includeXml: true, cancellationToken).ConfigureAwait(false);
    }
}

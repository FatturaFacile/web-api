// <copyright file="GenerateSelfInvoiceFromPassiveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="GenerateSelfInvoiceFromPassiveCommand"/>.</summary>
/// <param name="generator">The generator of the self-invoices of supplier invoices.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GenerateSelfInvoiceFromPassiveCommandHandler(PassiveSelfInvoiceGenerator generator, SelfInvoicePresenter presenter)
    : IRequestHandler<GenerateSelfInvoiceFromPassiveCommand, SelfInvoiceDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(GenerateSelfInvoiceFromPassiveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(GenerateSelfInvoiceFromPassiveCommand request, CancellationToken cancellationToken)
    {
        var invoice = await generator.GenerateAsync(request, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, request.IncludeXml, cancellationToken).ConfigureAwait(false);
    }
}

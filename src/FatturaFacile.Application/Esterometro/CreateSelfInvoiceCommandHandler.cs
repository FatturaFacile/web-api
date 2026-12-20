// <copyright file="CreateSelfInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="CreateSelfInvoiceCommand"/>.</summary>
/// <param name="generator">The generator of manual self-invoices.</param>
/// <param name="presenter">The presenter.</param>
public sealed class CreateSelfInvoiceCommandHandler(ManualSelfInvoiceGenerator generator, SelfInvoicePresenter presenter)
    : IRequestHandler<CreateSelfInvoiceCommand, SelfInvoiceDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(CreateSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(CreateSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await generator.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, request.IncludeXml, cancellationToken).ConfigureAwait(false);
    }
}

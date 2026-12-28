// <copyright file="GetFiscalReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="GetFiscalReceiptQuery"/>.</summary>
/// <param name="emissions">The documents.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetFiscalReceiptQueryHandler(IRepository<FiscalReceiptEmission> emissions, FiscalReceiptPresenter presenter) : IRequestHandler<GetFiscalReceiptQuery, FiscalReceiptDto>
{
    /// <inheritdoc/>
    public Task<FiscalReceiptDto> Handle(GetFiscalReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalReceiptDto> HandleCoreAsync(GetFiscalReceiptQuery request, CancellationToken cancellationToken)
    {
        var emission = await emissions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalReceiptEmission), request.Id);
        return await presenter.DetailAsync(emission, cancellationToken).ConfigureAwait(false);
    }
}

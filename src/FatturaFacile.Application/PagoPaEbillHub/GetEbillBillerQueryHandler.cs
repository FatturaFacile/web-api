// <copyright file="GetEbillBillerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="GetEbillBillerQuery"/>.</summary>
/// <param name="store">The biller profiles.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetEbillBillerQueryHandler(EbillBillerStore store, EbillBillerPresenter presenter)
    : IRequestHandler<GetEbillBillerQuery, EbillBillerDto>
{
    /// <inheritdoc/>
    public Task<EbillBillerDto> Handle(GetEbillBillerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillBillerDto> HandleCoreAsync(GetEbillBillerQuery request, CancellationToken cancellationToken)
    {
        var profile = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(profile, cancellationToken).ConfigureAwait(false);
    }
}

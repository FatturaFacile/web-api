// <copyright file="GetArubaConfigurationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaConfigurationQuery"/>: a company without configuration gets the defaults.</summary>
/// <param name="store">The configuration store.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetArubaConfigurationQueryHandler(ArubaConfigurationStore store, ArubaConfigurationPresenter presenter)
    : IRequestHandler<GetArubaConfigurationQuery, ArubaConfigurationDto>
{
    /// <inheritdoc/>
    public Task<ArubaConfigurationDto> Handle(GetArubaConfigurationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ArubaConfigurationDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var configuration = await store.FindAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(configuration, newWebhookSecret: null, cancellationToken).ConfigureAwait(false);
    }
}

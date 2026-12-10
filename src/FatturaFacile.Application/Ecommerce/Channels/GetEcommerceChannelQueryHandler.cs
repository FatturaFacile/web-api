// <copyright file="GetEcommerceChannelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Handles <see cref="GetEcommerceChannelQuery"/>.
/// </summary>
/// <param name="catalogue">The channels.</param>
/// <param name="presenter">The channel presenter.</param>
public sealed class GetEcommerceChannelQueryHandler(EcommerceChannelCatalogue catalogue, EcommerceChannelPresenter presenter)
    : IRequestHandler<GetEcommerceChannelQuery, EcommerceChannelDto>
{
    /// <inheritdoc/>
    public Task<EcommerceChannelDto> Handle(GetEcommerceChannelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<EcommerceChannelDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        presenter.Present(await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false));
}

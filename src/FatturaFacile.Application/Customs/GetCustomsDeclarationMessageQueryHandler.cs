// <copyright file="GetCustomsDeclarationMessageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="GetCustomsDeclarationMessageQuery"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="composer">The messages.</param>
public sealed class GetCustomsDeclarationMessageQueryHandler(CustomsDeclarationStore store, CustomsMessageComposer composer)
    : IRequestHandler<GetCustomsDeclarationMessageQuery, CustomsMessage>
{
    /// <inheritdoc/>
    public Task<CustomsMessage> Handle(GetCustomsDeclarationMessageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsMessage> HandleCoreAsync(GetCustomsDeclarationMessageQuery request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        return await composer.ComposeAsync(declaration, lines, cancellationToken).ConfigureAwait(false);
    }
}

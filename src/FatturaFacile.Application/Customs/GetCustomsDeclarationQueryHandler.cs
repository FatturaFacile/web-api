// <copyright file="GetCustomsDeclarationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="GetCustomsDeclarationQuery"/>.</summary>
/// <param name="store">The declarations.</param>
public sealed class GetCustomsDeclarationQueryHandler(CustomsDeclarationStore store)
    : IRequestHandler<GetCustomsDeclarationQuery, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(GetCustomsDeclarationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(GetCustomsDeclarationQuery request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines);
    }
}

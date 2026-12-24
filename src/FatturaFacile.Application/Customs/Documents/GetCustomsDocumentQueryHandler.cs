// <copyright file="GetCustomsDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Customs.Documents;

/// <summary>Handles <see cref="GetCustomsDocumentQuery"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="renderer">The documents.</param>
public sealed class GetCustomsDocumentQueryHandler(CustomsDeclarationStore store, CustomsDocumentRenderer renderer)
    : IRequestHandler<GetCustomsDocumentQuery, CustomsFile>
{
    /// <inheritdoc/>
    public Task<CustomsFile> Handle(GetCustomsDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsFile> HandleCoreAsync(GetCustomsDocumentQuery request, CancellationToken cancellationToken)
    {
        var pair = request.Language ?? CustomsDocumentLabels.DefaultPair;
        if (!CustomsDocumentLabels.Pairs.ContainsKey(pair))
        {
            throw RequestValidationException.ForField("language", "The selected language is invalid.");
        }

        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        return await renderer.RenderAsync(request.Kind, declaration, lines, pair, cancellationToken).ConfigureAwait(false);
    }
}

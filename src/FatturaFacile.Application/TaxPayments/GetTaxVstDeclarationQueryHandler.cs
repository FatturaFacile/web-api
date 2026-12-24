// <copyright file="GetTaxVstDeclarationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="GetTaxVstDeclarationQuery"/>.</summary>
/// <param name="store">The records.</param>
public sealed class GetTaxVstDeclarationQueryHandler(TaxVstStore store)
    : IRequestHandler<GetTaxVstDeclarationQuery, TaxVstDeclarationDto>
{
    /// <inheritdoc/>
    public Task<TaxVstDeclarationDto> Handle(GetTaxVstDeclarationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstDeclarationDto> HandleCoreAsync(GetTaxVstDeclarationQuery request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireDeclarationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(declaration);
    }
}

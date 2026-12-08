// <copyright file="GetItalianVatLipeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Reads one communication.
/// </summary>
/// <param name="store">The store.</param>
public sealed class GetItalianVatLipeQueryHandler(ItalianVatLipeStore store) : IRequestHandler<GetItalianVatLipeQuery, ItalianVatLipeDto>
{
    /// <inheritdoc />
    public Task<ItalianVatLipeDto> Handle(GetItalianVatLipeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatLipeDto> HandleCoreAsync(GetItalianVatLipeQuery query, CancellationToken cancellationToken) =>
        ItalianVatLipePresenter.Present(await store.FindAsync(query.Id, cancellationToken).ConfigureAwait(false));
}

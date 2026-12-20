// <copyright file="GetIntrastatDeclarationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="GetIntrastatDeclarationQuery"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetIntrastatDeclarationQueryHandler(IntrastatDeclarationStore store, IntrastatDeclarationPresenter presenter)
    : IRequestHandler<GetIntrastatDeclarationQuery, IntrastatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<IntrastatDeclarationDto> Handle(GetIntrastatDeclarationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntrastatDeclarationDto> HandleCoreAsync(GetIntrastatDeclarationQuery request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentWithLinesAsync(declaration, cancellationToken).ConfigureAwait(false);
    }
}

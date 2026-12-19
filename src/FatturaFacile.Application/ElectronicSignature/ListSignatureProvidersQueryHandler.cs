// <copyright file="ListSignatureProvidersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="ListSignatureProvidersQuery"/>.</summary>
/// <param name="configs">The provider configurations.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListSignatureProvidersQueryHandler(IRepository<SignatureProviderConfig> configs, SignatureProviderPresenter presenter)
    : IRequestHandler<ListSignatureProvidersQuery, IReadOnlyList<SignatureProviderConfigDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SignatureProviderConfigDto>> Handle(ListSignatureProvidersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SignatureProviderConfigDto>> HandleCoreAsync(CancellationToken cancellationToken) =>
        presenter.MapAll(await configs.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false));
}

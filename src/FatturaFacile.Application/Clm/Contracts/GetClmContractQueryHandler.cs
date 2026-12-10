// <copyright file="GetClmContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="GetClmContractQuery"/>.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetClmContractQueryHandler(ClmCatalogue catalogue, ClmPresenter presenter) : IRequestHandler<GetClmContractQuery, ClmContractDetailDto>
{
    /// <inheritdoc/>
    public Task<ClmContractDetailDto> Handle(GetClmContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmContractDetailDto> HandleCoreAsync(GetClmContractQuery request, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(contract, cancellationToken).ConfigureAwait(false);
    }
}

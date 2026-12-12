// <copyright file="GetPalletBuildQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Reads one pallet.
/// </summary>
/// <param name="builds">The pallet builds.</param>
/// <param name="reader">The reader.</param>
public sealed class GetPalletBuildQueryHandler(IRepository<PalletBuild> builds, PalletBuildReader reader)
    : IRequestHandler<GetPalletBuildQuery, PalletBuildDto>
{
    /// <inheritdoc />
    public Task<PalletBuildDto> Handle(GetPalletBuildQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PalletBuildDto> HandleCoreAsync(GetPalletBuildQuery query, CancellationToken cancellationToken)
    {
        var build = await builds.GetByIdAsync(query.PalletBuildId, cancellationToken).ConfigureAwait(false) ?? throw PalletErrors.NotFound();
        return await reader.PresentOneAsync(build, cancellationToken).ConfigureAwait(false);
    }
}

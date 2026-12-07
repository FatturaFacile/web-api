// <copyright file="ListSssSectorsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Handles <see cref="ListSssSectorsQuery"/> with the catalog of <see cref="SaldosteuersatzSectors"/>.
/// </summary>
public sealed class ListSssSectorsQueryHandler : IRequestHandler<ListSssSectorsQuery, IReadOnlyList<SssSectorDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SssSectorDto>> Handle(ListSssSectorsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(SaldosteuersatzSectors.All);
    }
}

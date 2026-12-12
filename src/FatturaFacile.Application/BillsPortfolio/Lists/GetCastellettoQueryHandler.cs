// <copyright file="GetCastellettoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="GetCastellettoQuery"/>.</summary>
/// <param name="castelletto">The castelletto.</param>
public sealed class GetCastellettoQueryHandler(CastellettoReader castelletto) : IRequestHandler<GetCastellettoQuery, IReadOnlyList<CastellettoDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CastellettoDto>> Handle(GetCastellettoQuery request, CancellationToken cancellationToken) =>
        castelletto.AllAsync(cancellationToken);
}

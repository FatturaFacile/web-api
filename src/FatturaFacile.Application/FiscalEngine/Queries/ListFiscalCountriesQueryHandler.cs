// <copyright file="ListFiscalCountriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalEngine.Engines;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Returns the countries of the registered engines.
/// </summary>
/// <param name="engines">The engines.</param>
public sealed class ListFiscalCountriesQueryHandler(FiscalEngineRegistry engines)
    : IRequestHandler<ListFiscalCountriesQuery, IReadOnlyList<string>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<string>> Handle(ListFiscalCountriesQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(engines.Countries());
}

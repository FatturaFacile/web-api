// <copyright file="LandedCostHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Grid;
using FatturaFacile.Application.Procurement.LandedCosts;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The request parsing of the landed cost endpoints.
/// </summary>
public static class LandedCostHttp
{
    /// <summary>
    /// Builds the landed cost listing query from the query string (the "status" filter and the grid protocol).
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListLandedCostsQuery ReadList(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var status = query.TryGetValue("status", out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
        return new ListLandedCostsQuery(GridRequestReader.Read(query), status);
    }
}

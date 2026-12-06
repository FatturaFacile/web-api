// <copyright file="GrIrClosingHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Grid;
using FatturaFacile.Application.Procurement.GrIrClosings;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The request parsing of the GR/IR closing endpoints.
/// </summary>
public static class GrIrClosingHttp
{
    /// <summary>
    /// Builds the closing listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListGrIrClosingsQuery ReadList(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListGrIrClosingsQuery(GridRequestReader.Read(query));
    }

    /// <summary>
    /// Builds the preview query from the "period" of the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static PreviewGrIrClosingQuery ReadPreview(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var period = query.TryGetValue("period", out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
        return new PreviewGrIrClosingQuery(period);
    }
}

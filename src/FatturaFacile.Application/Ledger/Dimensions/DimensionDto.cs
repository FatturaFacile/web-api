// <copyright file="DimensionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Dimensions;

/// <summary>
/// A cost center or a profit center as the API shows it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="IsActive">Whether the center can still be used.</param>
public sealed record DimensionDto(Guid Id, string Code, string Name, bool IsActive)
{
    /// <summary>
    /// Builds the DTO of a dimension.
    /// </summary>
    /// <param name="dimension">The cost center or the profit center.</param>
    /// <returns>The DTO.</returns>
    public static DimensionDto From(IAnalysisDimension dimension)
    {
        ArgumentNullException.ThrowIfNull(dimension);
        return new DimensionDto(dimension.Id, dimension.Code, dimension.Name, dimension.IsActive);
    }
}

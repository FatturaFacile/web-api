// <copyright file="QmcWorkOrderAssetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>The asset of a work order.</summary>
public sealed record QmcWorkOrderAssetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;
}

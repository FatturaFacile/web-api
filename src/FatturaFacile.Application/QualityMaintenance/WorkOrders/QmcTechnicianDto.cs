// <copyright file="QmcTechnicianDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>A technician of a work order.</summary>
public sealed record QmcTechnicianDto
{
    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }
}

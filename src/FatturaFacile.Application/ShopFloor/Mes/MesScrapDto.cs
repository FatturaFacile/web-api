// <copyright file="MesScrapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The scrap of a declaration.</summary>
public sealed record MesScrapDto
{
    /// <summary>Gets the declaration.</summary>
    public Guid ProductionDeclarationId { get; init; }

    /// <summary>Gets the scrapped pieces.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the defect reason.</summary>
    public string DefectReason { get; init; } = string.Empty;

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}

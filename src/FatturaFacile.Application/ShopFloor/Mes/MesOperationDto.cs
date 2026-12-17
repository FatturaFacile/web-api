// <copyright file="MesOperationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The operation of a board row.</summary>
public sealed record MesOperationDto
{
    /// <summary>Gets the operation of the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the sequence.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the confirmed good quantity.</summary>
    public string CompletedQuantity { get; init; } = "0.0000";

    /// <summary>Gets the confirmed scrap.</summary>
    public string ScrappedQuantity { get; init; } = "0.0000";
}

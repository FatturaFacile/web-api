// <copyright file="MesDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>A declaration of a phase.</summary>
public sealed record MesDeclarationDto
{
    /// <summary>Gets the declaration.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the operator.</summary>
    public Guid? OperatorId { get; init; }

    /// <summary>Gets the good pieces.</summary>
    public decimal GoodQuantity { get; init; }

    /// <summary>Gets the scrapped pieces.</summary>
    public decimal ScrapQuantity { get; init; }

    /// <summary>Gets the instant.</summary>
    public DateTime DeclaredAt { get; init; }
}

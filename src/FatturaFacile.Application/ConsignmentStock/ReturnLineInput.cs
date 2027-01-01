// <copyright file="ReturnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A line of a return: a lot position, or a product allocated to the oldest delivery notes.
/// </summary>
/// <param name="LotPositionId">The lot.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record ReturnLineInput(Guid? LotPositionId, Guid? ProductId, decimal? Quantity);

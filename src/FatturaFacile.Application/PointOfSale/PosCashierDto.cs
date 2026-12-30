// <copyright file="PosCashierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The cashier printed on a receipt or report.</summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
public sealed record PosCashierDto(Guid Id, string? Name);

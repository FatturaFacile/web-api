// <copyright file="PosConflictDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Something a manager has to look at on a sale that was kept.</summary>
/// <param name="Code">The problem code.</param>
/// <param name="Message">The translated message.</param>
/// <param name="ProductId">The product concerned, if any.</param>
public sealed record PosConflictDto(string Code, string Message, Guid? ProductId = null);

// <copyright file="AsnUnitLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A quantity packed in a logistic unit.
/// </summary>
/// <param name="AsnLineId">The notice line.</param>
/// <param name="LineNumber">The position of the notice line.</param>
/// <param name="Quantity">The packed quantity.</param>
public sealed record AsnUnitLineDto(
    Guid AsnLineId,
    int? LineNumber,
    string Quantity);

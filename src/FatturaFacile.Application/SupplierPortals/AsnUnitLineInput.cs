// <copyright file="AsnUnitLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The quantity of a notice line packed in a logistic unit.
/// </summary>
/// <param name="LineNumber">The position of the notice line, from one.</param>
/// <param name="Quantity">The packed quantity.</param>
public sealed record AsnUnitLineInput(
    int? LineNumber,
    decimal? Quantity);

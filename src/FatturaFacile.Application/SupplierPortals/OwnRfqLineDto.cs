// <copyright file="OwnRfqLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A requested line.</summary>
/// <param name="Id">The line.</param>
/// <param name="LineNumber">The number.</param>
/// <param name="Description">What is requested.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Uom">The unit.</param>
/// <param name="RequiredByDate">When it is needed.</param>
public sealed record OwnRfqLineDto(Guid Id, int LineNumber, string Description, string Quantity, string Uom, DateOnly? RequiredByDate);

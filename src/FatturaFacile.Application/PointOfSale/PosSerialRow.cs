// <copyright file="PosSerialRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A serial number in stock.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ProductId">The product.</param>
/// <param name="SerialNumber">The serial number.</param>
public sealed record PosSerialRow(Guid Id, Guid ProductId, string SerialNumber);

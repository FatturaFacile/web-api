// <copyright file="CpqOrderConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// The sales order an accepted quote was converted into.
/// </summary>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="OrderNumber">The order number.</param>
public sealed record CpqOrderConversionDto(Guid SalesOrderId, string OrderNumber);

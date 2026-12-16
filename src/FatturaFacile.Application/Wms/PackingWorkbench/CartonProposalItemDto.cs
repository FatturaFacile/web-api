// <copyright file="CartonProposalItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The units of one order line in a proposed parcel.
/// </summary>
/// <param name="SalesOrderLineId">The order line.</param>
/// <param name="Sku">The item.</param>
/// <param name="Quantity">The units.</param>
public sealed record CartonProposalItemDto(Guid SalesOrderLineId, string Sku, decimal Quantity);

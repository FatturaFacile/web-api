// <copyright file="ParcelItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A content line of a parcel as sent by the client.
/// </summary>
/// <param name="SalesOrderLineId">The order line the units serve.</param>
/// <param name="Quantity">The units.</param>
/// <param name="LotId">The lot the units come from.</param>
public sealed record ParcelItemInput(Optional<Guid?> SalesOrderLineId, Optional<decimal?> Quantity, Optional<Guid?> LotId);

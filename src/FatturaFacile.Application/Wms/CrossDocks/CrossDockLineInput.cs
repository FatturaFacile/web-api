// <copyright file="CrossDockLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// A line of a cross-dock order as sent by the client.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="InboundQuantity">The quantity expected.</param>
/// <param name="OutboundQuantity">The quantity matched to the outbound side.</param>
public sealed record CrossDockLineInput(Optional<Guid?> StockItemId, Optional<decimal?> InboundQuantity, Optional<decimal?> OutboundQuantity);

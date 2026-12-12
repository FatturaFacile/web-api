// <copyright file="GetShipmentLabelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Prints the label of a shipment, assigning its tracking number on the first print.
/// </summary>
/// <param name="ShipmentId">The shipment.</param>
/// <param name="Format">"zpl" (default) or "pdf".</param>
public sealed record GetShipmentLabelCommand(Guid ShipmentId, string? Format) : ICommand<ShipmentLabelFile>, ITransactionalRequest;

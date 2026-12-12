// <copyright file="ShipmentWaybill.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The waybill of a shipment.
/// </summary>
/// <param name="Sender">The sender.</param>
/// <param name="Recipient">The recipient.</param>
/// <param name="Goods">The packages.</param>
/// <param name="TotalPackages">The number of packages.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="CrossBorder">Whether the goods leave the country of the warehouse.</param>
/// <param name="ContainerTypes">The container types.</param>
public sealed record ShipmentWaybill(
    ShipmentWaybillSender Sender,
    ShipmentRecipientDto Recipient,
    IReadOnlyList<ShipmentWaybillGoods> Goods,
    int TotalPackages,
    decimal GrossWeightKg,
    bool CrossBorder,
    IReadOnlyList<string> ContainerTypes);

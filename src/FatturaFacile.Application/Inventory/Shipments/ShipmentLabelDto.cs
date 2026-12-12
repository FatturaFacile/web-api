// <copyright file="ShipmentLabelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// The label of a shipment as it is downloaded.
/// </summary>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes of the label.</param>
/// <param name="FileName">The file name to suggest, if any.</param>
public sealed record ShipmentLabelDto(string ContentType, ReadOnlyMemory<byte> Content, string? FileName);

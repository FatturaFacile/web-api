// <copyright file="ShipmentLabelFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// A shipping label ready to print.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record ShipmentLabelFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);

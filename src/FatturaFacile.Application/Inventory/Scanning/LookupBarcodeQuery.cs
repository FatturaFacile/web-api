// <copyright file="LookupBarcodeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Looks up a scanned code: read only resolution for handhelds.
/// </summary>
/// <param name="Code">The scanned code (required, at most 200 characters).</param>
/// <param name="WarehouseId">The warehouse to limit the stock to.</param>
public sealed record LookupBarcodeQuery(string? Code, Guid? WarehouseId) : IQuery<BarcodeLookupResult>;

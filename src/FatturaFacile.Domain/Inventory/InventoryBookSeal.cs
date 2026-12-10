// <copyright file="InventoryBookSeal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The payload of an inventory book export with its checksum and its author.
/// </summary>
/// <param name="Payload">The JSON of the whole book.</param>
/// <param name="Checksum">The SHA-256 of the payload (lower-case hexadecimal).</param>
/// <param name="GeneratedBy">The user that generated the export.</param>
/// <param name="GeneratedAt">When the export was generated.</param>
public sealed record InventoryBookSeal(string Payload, string Checksum, Guid? GeneratedBy, DateTime GeneratedAt);

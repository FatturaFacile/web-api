// <copyright file="InventoryBookDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The CSV of a stored inventory book export.
/// </summary>
/// <param name="Csv">The CSV text.</param>
/// <param name="Year">The fiscal year, for the file name.</param>
/// <param name="Checksum">The SHA-256 of the stored payload.</param>
public sealed record InventoryBookDownload(string Csv, int Year, string Checksum);

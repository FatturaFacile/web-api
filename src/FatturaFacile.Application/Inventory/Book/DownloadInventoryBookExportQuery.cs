// <copyright file="DownloadInventoryBookExportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Renders a stored inventory book export as CSV. It needs the "inventory.book.export" permission.
/// </summary>
/// <param name="Id">The export.</param>
public sealed record DownloadInventoryBookExportQuery(Guid Id) : IQuery<InventoryBookDownload>;

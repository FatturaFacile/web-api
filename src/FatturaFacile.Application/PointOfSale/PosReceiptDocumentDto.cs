// <copyright file="PosReceiptDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The document of a sale.</summary>
/// <param name="Type">The document type.</param>
/// <param name="Number">The invoice number, if any.</param>
public sealed record PosReceiptDocumentDto(string Type, string? Number);

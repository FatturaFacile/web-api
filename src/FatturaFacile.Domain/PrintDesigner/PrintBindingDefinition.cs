// <copyright file="PrintBindingDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>A standard data binding a template may use.</summary>
/// <param name="Path">The data path, for example Document.Customer.VatNumber.</param>
/// <param name="Category">The category.</param>
/// <param name="DataType">The data type, see <see cref="PrintFieldDataTypes"/>.</param>
/// <param name="Documents">The document types the field applies to; the single value * means all of them.</param>
public sealed record PrintBindingDefinition(string Path, string Category, string DataType, IReadOnlyList<string> Documents);

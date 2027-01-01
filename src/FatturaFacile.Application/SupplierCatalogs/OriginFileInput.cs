// <copyright file="OriginFileInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>An uploaded proof.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The content.</param>
public sealed record OriginFileInput(string FileName, ReadOnlyMemory<byte> Content);

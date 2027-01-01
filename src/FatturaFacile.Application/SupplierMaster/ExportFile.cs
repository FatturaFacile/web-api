// <copyright file="ExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A generated export.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The file name.</param>
public sealed record ExportFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName);

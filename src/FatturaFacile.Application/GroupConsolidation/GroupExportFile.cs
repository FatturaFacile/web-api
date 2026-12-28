// <copyright file="GroupExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A generated file.</summary>
/// <param name="FileName">The name offered to the user.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record GroupExportFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);

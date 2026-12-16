// <copyright file="WipExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>An exported valuation schedule.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The file name.</param>
public sealed record WipExportFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName);

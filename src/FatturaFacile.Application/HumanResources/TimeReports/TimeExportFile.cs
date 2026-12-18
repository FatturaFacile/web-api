// <copyright file="TimeExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>A generated export file.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record TimeExportFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);

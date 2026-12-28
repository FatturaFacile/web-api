// <copyright file="WithholdingExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A file of the module ready to be downloaded.</summary>
/// <param name="Content">The bytes of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The name the file is offered under.</param>
public sealed record WithholdingExportFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName);

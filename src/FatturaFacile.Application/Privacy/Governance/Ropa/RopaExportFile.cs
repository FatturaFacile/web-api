// <copyright file="RopaExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// A generated export of the processing activity register.
/// </summary>
/// <param name="Content">The file content.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The suggested file name.</param>
[SuppressMessage("Design", "CA1819:Properties should not return arrays", Justification = "The binary payload of a generated file.")]
public sealed record RopaExportFile(byte[] Content, string ContentType, string FileName);

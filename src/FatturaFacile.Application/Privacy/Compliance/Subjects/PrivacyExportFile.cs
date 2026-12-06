// <copyright file="PrivacyExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// A file produced by an export, handed to the caller as a download.
/// </summary>
/// <param name="FileName">The download file name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes of the file.</param>
public sealed record PrivacyExportFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);

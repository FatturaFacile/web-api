// <copyright file="DocumentDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>A stored file version to be sent to the client.</summary>
/// <param name="FileName">The safe file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="Extension">The extension.</param>
/// <param name="ChecksumSha256">The verified checksum.</param>
/// <param name="Content">The content.</param>
public sealed record DocumentDownload(string FileName, string? MimeType, string Extension, string ChecksumSha256, ReadOnlyMemory<byte> Content);

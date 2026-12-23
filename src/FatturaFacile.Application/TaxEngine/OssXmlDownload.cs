// <copyright file="OssXmlDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The content of an exported XML file.</summary>
/// <param name="FileName">The name.</param>
/// <param name="Sha256Checksum">The digest.</param>
/// <param name="Content">The document.</param>
public sealed record OssXmlDownload(
    string FileName,
    string Sha256Checksum,
    string Content);

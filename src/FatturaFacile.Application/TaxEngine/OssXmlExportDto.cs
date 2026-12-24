// <copyright file="OssXmlExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>An exported XML file.</summary>
/// <param name="FileId">The file.</param>
/// <param name="FileName">The name.</param>
/// <param name="SchemaVersion">The schema.</param>
/// <param name="Sha256Checksum">The digest.</param>
/// <param name="XsdValid">Schema validity.</param>
/// <param name="DownloadUrl">Where to download it.</param>
public sealed record OssXmlExportDto(
    Guid FileId,
    string FileName,
    string SchemaVersion,
    string Sha256Checksum,
    bool XsdValid,
    string DownloadUrl);

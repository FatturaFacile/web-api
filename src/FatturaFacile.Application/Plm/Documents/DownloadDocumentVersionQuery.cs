// <copyright file="DownloadDocumentVersionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Reads a stored file version after verifying its checksum.</summary>
/// <param name="Id">The document.</param>
/// <param name="Version">The version number.</param>
public sealed record DownloadDocumentVersionQuery(Guid Id, int Version) : IQuery<DocumentDownload>;

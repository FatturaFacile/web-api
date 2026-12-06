// <copyright file="RfqFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A file to store or to stream: an uploaded attachment, a quote file or a download.
/// </summary>
/// <param name="FileName">The client file name.</param>
/// <param name="ContentType">The MIME type.</param>
/// <param name="Content">The content.</param>
public sealed record RfqFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);

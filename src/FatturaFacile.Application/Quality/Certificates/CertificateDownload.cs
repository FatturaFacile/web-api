// <copyright file="CertificateDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>The PDF of a certificate.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The bytes.</param>
public sealed record CertificateDownload(string FileName, ReadOnlyMemory<byte> Content);

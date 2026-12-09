// <copyright file="DownloadAcademyCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// The PDF certificate of the caller for a completed track.
/// </summary>
/// <param name="TrackId">The track.</param>
/// <param name="VerificationBaseAddress">The public address the certificate code is appended to.</param>
/// <param name="Locale">The requested locale.</param>
public sealed record DownloadAcademyCertificateQuery(Guid TrackId, string VerificationBaseAddress, string? Locale)
    : IQuery<AcademyCertificateFile>, IAcademyLocaleRequest;

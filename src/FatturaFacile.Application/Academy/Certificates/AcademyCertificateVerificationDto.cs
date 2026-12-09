// <copyright file="AcademyCertificateVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// What is printed on a certificate; never the tenant or the user.
/// </summary>
/// <param name="Valid">Always true for a found certificate.</param>
/// <param name="CertificateCode">The code.</param>
/// <param name="HolderName">The holder.</param>
/// <param name="TrackCode">The track code.</param>
/// <param name="TrackTitle">The track title.</param>
/// <param name="TotalXp">The experience points.</param>
/// <param name="IssuedAt">When it was issued.</param>
public sealed record AcademyCertificateVerificationDto(
    bool Valid,
    string CertificateCode,
    string HolderName,
    string TrackCode,
    string TrackTitle,
    int TotalXp,
    DateTime IssuedAt);

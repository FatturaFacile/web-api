// <copyright file="CustomsCertificateEligibilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>What can be issued for an invoice.</summary>
/// <param name="Evaluation">The origin evaluation.</param>
/// <param name="AllowedTypes">The certificate types that can be issued.</param>
/// <param name="Lines">The proposed goods lines.</param>
/// <param name="MissingHsCodes">The number of lines without a tariff code.</param>
public sealed record CustomsCertificateEligibilityDto(
    CustomsCertificateEvaluationDto Evaluation,
    IReadOnlyList<string> AllowedTypes,
    IReadOnlyList<CustomsCertificateLineDto> Lines,
    int MissingHsCodes);

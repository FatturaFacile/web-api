// <copyright file="VerifyAcademyCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// The public verification of a certificate code.
/// </summary>
/// <param name="CertificateCode">The code.</param>
/// <param name="Locale">The requested locale.</param>
public sealed record VerifyAcademyCertificateQuery(string CertificateCode, string? Locale) : IQuery<AcademyCertificateVerificationDto>, IAcademyLocaleRequest;

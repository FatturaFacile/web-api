// <copyright file="SigningCertificateInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>What is known of the certificate a company signs with.</summary>
/// <param name="Subject">The subject of the certificate.</param>
/// <param name="NotBefore">The first moment the certificate is valid, in UTC.</param>
/// <param name="NotAfter">The last moment the certificate is valid, in UTC.</param>
public sealed record SigningCertificateInfo(string Subject, DateTime NotBefore, DateTime NotAfter);

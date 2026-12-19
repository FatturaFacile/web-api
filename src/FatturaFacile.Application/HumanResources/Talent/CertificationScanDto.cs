// <copyright file="CertificationScanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>The result of a scan of the expiring certifications.</summary>
public sealed record CertificationScanDto
{
    /// <summary>Gets the number of certifications that were marked as expiring or expired and alerted.</summary>
    public int ExpiringCertificationsAlerted { get; init; }
}

// <copyright file="CertificateMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Shapes a certificate, revealing its protected fields.</summary>
public static class CertificateMapping
{
    /// <summary>Shapes a certificate.</summary>
    /// <param name="certificate">The certificate.</param>
    /// <param name="memberName">The name of the person, when known.</param>
    /// <param name="today">The current day.</param>
    /// <param name="protector">The field protection.</param>
    /// <returns>The shaped record.</returns>
    public static CertificateDto ToDto(AssociationMedicalCertificate certificate, string? memberName, DateOnly today, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        return new CertificateDto(
            certificate.Id,
            certificate.MemberId,
            memberName,
            certificate.DisciplineId,
            certificate.Kind,
            certificate.IssuedOn,
            certificate.ExpiresOn,
            certificate.ExpiresOn < today,
            certificate.Path is not null,
            protector.Reveal(certificate.PhysicianProtected),
            protector.Reveal(certificate.NotesProtected));
    }
}

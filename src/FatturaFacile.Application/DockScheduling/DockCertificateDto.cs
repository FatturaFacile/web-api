// <copyright file="DockCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A dwell time certificate.</summary>
/// <param name="IssuedAt">The issued at.</param>
/// <param name="IntegrityHash">The integrity hash.</param>
/// <param name="CertificateNumber">The certificate number.</param>
/// <param name="LegalBasis">The legal basis.</param>
/// <param name="GracePeriodMinutes">The grace period minutes.</param>
/// <param name="LiabilityClassification">The liability classification.</param>
/// <param name="Appointment">The appointment.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="Milestones">The milestones.</param>
/// <param name="Metrics">The metrics.</param>
/// <param name="ChainValid">The chain valid.</param>
public sealed record DockCertificateDto(
    DateTime IssuedAt,
    string IntegrityHash,
    string CertificateNumber,
    string LegalBasis,
    int GracePeriodMinutes,
    string LiabilityClassification,
    DockCertificateAppointmentDto Appointment,
    DockCertificateCarrierDto Carrier,
    IReadOnlyList<DockCertificateMilestoneDto> Milestones,
    DockCertificateMetricsDto Metrics,
    bool ChainValid);

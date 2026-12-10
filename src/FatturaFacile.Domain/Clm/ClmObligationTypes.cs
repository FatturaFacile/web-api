// <copyright file="ClmObligationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The kinds of CLM contract obligation.
/// </summary>
public static class ClmObligationTypes
{
    /// <summary>The value "Deliverable".</summary>
    public const string Deliverable = "Deliverable";

    /// <summary>The value "InsuranceCertificateRenewal".</summary>
    public const string InsuranceCertificateRenewal = "InsuranceCertificateRenewal";

    /// <summary>The value "PriceReview".</summary>
    public const string PriceReview = "PriceReview";

    /// <summary>The value "AuditRight".</summary>
    public const string AuditRight = "AuditRight";

    /// <summary>The value "MinimumVolumeCommitment".</summary>
    public const string MinimumVolumeCommitment = "MinimumVolumeCommitment";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Deliverable, InsuranceCertificateRenewal, PriceReview, AuditRight, MinimumVolumeCommitment];
}

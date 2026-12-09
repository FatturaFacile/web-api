// <copyright file="AcademyCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// The certificate of a user who completed every mission of a track. The code is the public verification handle.
/// </summary>
public sealed class AcademyCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The maximum length of the holder name.</summary>
    public const int HolderNameMaxLength = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="AcademyCertificate"/> class.
    /// </summary>
    /// <param name="userId">The holder.</param>
    /// <param name="trackId">The track.</param>
    /// <param name="certificateCode">The verification code.</param>
    /// <param name="holderName">The name printed on the certificate.</param>
    /// <param name="totalXp">The experience points of the track.</param>
    /// <param name="issuedAt">When it was issued.</param>
    public AcademyCertificate(Guid userId, Guid trackId, string certificateCode, string holderName, int totalXp, DateTime issuedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(certificateCode);
        ArgumentNullException.ThrowIfNull(holderName);
        ArgumentOutOfRangeException.ThrowIfNegative(totalXp);
        UserId = userId;
        TrackId = trackId;
        CertificateCode = certificateCode;
        HolderName = holderName.Length > HolderNameMaxLength ? holderName[..HolderNameMaxLength] : holderName;
        TotalXp = totalXp;
        IssuedAt = issuedAt;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the holder.</summary>
    public Guid UserId { get; }

    /// <summary>Gets the track.</summary>
    public Guid TrackId { get; }

    /// <summary>Gets the verification code.</summary>
    public string CertificateCode { get; }

    /// <summary>Gets the name printed on the certificate.</summary>
    public string HolderName { get; }

    /// <summary>Gets the experience points of the track.</summary>
    public int TotalXp { get; }

    /// <summary>Gets when it was issued.</summary>
    public DateTime IssuedAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

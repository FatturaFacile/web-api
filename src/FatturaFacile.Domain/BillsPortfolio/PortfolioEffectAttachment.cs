// <copyright file="PortfolioEffectAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// A scan of one side of an effect, table "portfolio_effect_attachments" (Laravel "EffectAttachment").
/// </summary>
/// <param name="portfolioEffectId">The effect.</param>
/// <param name="side">"FRONT" or "BACK".</param>
/// <param name="storagePath">Where the file is stored.</param>
/// <param name="originalName">The name of the uploaded file.</param>
/// <param name="mimeType">The MIME type.</param>
/// <param name="sizeBytes">The size.</param>
/// <param name="sha256">The SHA-256 digest, lowercase hexadecimal.</param>
public sealed class PortfolioEffectAttachment(Guid portfolioEffectId, string side, string storagePath, string originalName, string mimeType, int sizeBytes, string sha256)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The front of the instrument.</summary>
    public const string Front = "FRONT";

    /// <summary>The back of the instrument.</summary>
    public const string Back = "BACK";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the effect.</summary>
    public Guid PortfolioEffectId { get; } = portfolioEffectId;

    /// <summary>Gets the side.</summary>
    public string Side { get; } = side;

    /// <summary>Gets the storage path.</summary>
    public string StoragePath { get; } = storagePath;

    /// <summary>Gets the name of the uploaded file.</summary>
    public string OriginalName { get; } = originalName;

    /// <summary>Gets the MIME type.</summary>
    public string MimeType { get; } = mimeType;

    /// <summary>Gets the size in bytes.</summary>
    public int SizeBytes { get; } = sizeBytes;

    /// <summary>Gets the SHA-256 digest.</summary>
    public string Sha256 { get; } = sha256;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

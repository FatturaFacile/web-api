// <copyright file="IntrastatTransmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intrastat;

/// <summary>An attempt to transmit a declaration to the customs agency ("intrastat_transmissions").</summary>
public sealed class IntrastatTransmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the declaration.</summary>
    public Guid DeclarationId { get; set; }

    /// <summary>Gets or sets the transmission channel, see <see cref="IntrastatTransmissionChannels"/>.</summary>
    public string Channel { get; set; } = IntrastatTransmissionChannels.Sandbox;

    /// <summary>Gets or sets the name of the file that was built.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 digest of the file, in lower case hexadecimal.</summary>
    public string ContentSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the outcome, see <see cref="IntrastatTransmissionStatuses"/>.</summary>
    public string Status { get; set; } = IntrastatTransmissionStatuses.Delivered;

    /// <summary>Gets or sets the protocol number the channel answered with.</summary>
    public string? ProtocolNumber { get; set; }

    /// <summary>Gets or sets what the channel or the checks said about the attempt.</summary>
    public string? Detail { get; set; }

    /// <summary>Gets or sets when the attempt was made.</summary>
    public DateTime AttemptedAt { get; set; }

    /// <summary>Gets or sets the user who made the attempt.</summary>
    public Guid? AttemptedBy { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

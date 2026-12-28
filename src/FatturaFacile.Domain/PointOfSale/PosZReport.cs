// <copyright file="PosZReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>
/// The Z report of a closed shift (table "pos_z_reports"). Written once: it is never changed or deleted, its number runs
/// without gaps per till and its hash chains it to the previous report of the till.
/// </summary>
public sealed class PosZReport : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the shift.</summary>
    public Guid PosSessionId { get; set; }

    /// <summary>Gets or sets the till.</summary>
    public Guid PosTerminalId { get; set; }

    /// <summary>Gets or sets the progressive number of the till, starting at one.</summary>
    public int SequenceNumber { get; set; }

    /// <summary>Gets or sets the printed number.</summary>
    public string ReportNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the figures as JSON.</summary>
    public string PayloadJson { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the previous hash, the number and the figures.</summary>
    public string ContentHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the hash of the previous report of the till.</summary>
    public string? PreviousHash { get; set; }

    /// <summary>Gets or sets the general ledger entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets who closed the shift.</summary>
    public Guid? GeneratedBy { get; set; }

    /// <summary>Gets or sets when the report was made.</summary>
    public DateTime GeneratedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

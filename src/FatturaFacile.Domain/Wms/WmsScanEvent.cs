// <copyright file="WmsScanEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// One scan of a terminal, kept for the supervisor console.
/// </summary>
public sealed class WmsScanEvent : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the registered device.</summary>
    public Guid? DeviceId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the flow.</summary>
    public string Workflow { get; init; } = string.Empty;

    /// <summary>Gets the step of the flow.</summary>
    public string? Step { get; init; }

    /// <summary>Gets the operation.</summary>
    public string Operation { get; init; } = string.Empty;

    /// <summary>Gets the scanned text.</summary>
    public string RawScan { get; init; } = string.Empty;

    /// <summary>Gets the symbology.</summary>
    public string? Symbology { get; init; }

    /// <summary>Gets the kind of code.</summary>
    public string? ScanKind { get; init; }

    /// <summary>Gets the kind of record found.</summary>
    public string? ResolvedType { get; init; }

    /// <summary>Gets the decoded attributes as JSON.</summary>
    public string? Parsed { get; init; }

    /// <summary>Gets the feedback signal.</summary>
    public string Signal { get; init; } = WmsScanSignals.Success;

    /// <summary>Gets the code of a warning or refusal.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the feedback text.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Gets the processing time in milliseconds.</summary>
    public int? LatencyMs { get; init; }

    /// <summary>Gets the client event.</summary>
    public string? ClientEventUuid { get; init; }

    /// <summary>Gets when the code was scanned.</summary>
    public DateTime ScannedAt { get; init; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}

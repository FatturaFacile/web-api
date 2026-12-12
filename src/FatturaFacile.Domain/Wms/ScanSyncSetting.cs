// <copyright file="ScanSyncSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The offline synchronisation settings of a company: the conflict policy every terminal follows unless its scanner profile names
/// its own, table "wms_scan_sync_settings" (Laravel "WmsScanSyncSetting").
/// </summary>
public sealed class ScanSyncSetting : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScanSyncSetting"/> class.
    /// </summary>
    /// <param name="conflictPolicy">The conflict policy.</param>
    public ScanSyncSetting(string conflictPolicy)
    {
        ConflictPolicy = WmsScanConflictPolicies.Manual;
        Change(conflictPolicy);
    }

    /// <summary>Initializes a new instance of the <see cref="ScanSyncSetting"/> class for the persistence layer.</summary>
    private ScanSyncSetting()
    {
        ConflictPolicy = WmsScanConflictPolicies.Manual;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the conflict policy.</summary>
    public string ConflictPolicy { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Sets the conflict policy.</summary>
    /// <param name="conflictPolicy">The policy, see <see cref="WmsScanConflictPolicies"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The policy is unknown.</exception>
    public void Change(string conflictPolicy) =>
        ConflictPolicy = WmsScanConflictPolicies.All.Contains(conflictPolicy, StringComparer.Ordinal)
            ? conflictPolicy
            : throw new ArgumentOutOfRangeException(nameof(conflictPolicy), conflictPolicy, "Unknown conflict policy.");
}

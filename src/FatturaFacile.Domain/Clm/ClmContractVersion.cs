// <copyright file="ClmContractVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// An immutable version snapshot of a contract (table "clm_contract_versions").
/// </summary>
/// <param name="contractId">The contract.</param>
/// <param name="versionNumber">The number of the version, starting at 1.</param>
/// <param name="changeSummary">What changed.</param>
/// <param name="contentHash">The SHA-256 of the snapshot, in hexadecimal.</param>
/// <param name="snapshotPayload">The snapshot as a JSON object.</param>
public sealed class ClmContractVersion(Guid contractId, int versionNumber, string changeSummary, string contentHash, string snapshotPayload)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest change summary.</summary>
    public const int SummaryMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; } = contractId;

    /// <summary>Gets the number of the version.</summary>
    public int VersionNumber { get; } = versionNumber;

    /// <summary>Gets what changed.</summary>
    public string ChangeSummary { get; } = CatalogText.Required(changeSummary, SummaryMaxLength, nameof(changeSummary));

    /// <summary>Gets the changes as a JSON object.</summary>
    public string? DiffPayload { get; private set; }

    /// <summary>Gets the snapshot as a JSON object.</summary>
    public string SnapshotPayload { get; } = CatalogText.Required(snapshotPayload, int.MaxValue, nameof(snapshotPayload));

    /// <summary>Gets the document file of the version.</summary>
    public Guid? DocumentFileId { get; private set; }

    /// <summary>Gets the SHA-256 of the snapshot.</summary>
    public string ContentHash { get; } = CatalogText.Required(contentHash, 64, nameof(contentHash));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Attaches the changes and the document file.</summary>
    /// <param name="diffJson">The changes as a JSON object, or null.</param>
    /// <param name="documentFileId">The document file, or null.</param>
    public void Attach(string? diffJson, Guid? documentFileId)
    {
        DiffPayload = diffJson;
        DocumentFileId = documentFileId;
    }
}

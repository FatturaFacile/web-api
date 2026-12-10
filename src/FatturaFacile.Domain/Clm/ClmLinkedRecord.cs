// <copyright file="ClmLinkedRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The link between a contract and a record of another module (table "clm_contract_linked_records"): a subscription, a blanket
/// order, a vendor bill or an accrual.
/// </summary>
/// <param name="contractId">The contract.</param>
/// <param name="moduleCode">The module of the record, see <see cref="ClmLinkedModules"/>.</param>
/// <param name="linkedEntityId">The linked record.</param>
public sealed class ClmLinkedRecord(Guid contractId, string moduleCode, Guid linkedEntityId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; } = contractId;

    /// <summary>Gets the module of the linked record.</summary>
    public string ModuleCode { get; } = ClmLinkedModules.All.Contains(moduleCode, StringComparer.Ordinal)
        ? moduleCode
        : throw new ArgumentOutOfRangeException(nameof(moduleCode), moduleCode, "The module is not accepted.");

    /// <summary>Gets the kind of the linked record.</summary>
    public string LinkedEntityType { get; private set; } = string.Empty;

    /// <summary>Gets the linked record.</summary>
    public Guid LinkedEntityId { get; } = linkedEntityId;

    /// <summary>Gets the number or code of the linked record.</summary>
    public string? ExternalReference { get; private set; }

    /// <summary>Gets the committed amount.</summary>
    public decimal CommittedAmount { get; private set; }

    /// <summary>Gets the consumed amount.</summary>
    public decimal ConsumedAmount { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; private set; } = string.Empty;

    /// <summary>Gets a value indicating whether the contract indexation is passed on to the linked record.</summary>
    public bool SyncIndexation { get; private set; } = true;

    /// <summary>Gets when the amounts were last read from the linked record.</summary>
    public DateTime? LastSyncedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Reads the amounts from the linked record again.</summary>
    /// <param name="snapshot">What the linked record holds.</param>
    /// <param name="syncIndexation">Whether the contract indexation is passed on to the linked record.</param>
    /// <param name="syncedAt">The UTC instant.</param>
    public void Refresh(ClmLinkedRecordSnapshot snapshot, bool syncIndexation, DateTime syncedAt)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        LinkedEntityType = CatalogText.Required(snapshot.EntityType, 120, nameof(snapshot));
        ExternalReference = CatalogText.Optional(snapshot.Reference, 120, nameof(snapshot));
        CommittedAmount = Math.Round(snapshot.CommittedAmount, ClmContractAgreement.AmountScale, MidpointRounding.AwayFromZero);
        ConsumedAmount = Math.Round(snapshot.ConsumedAmount, ClmContractAgreement.AmountScale, MidpointRounding.AwayFromZero);
        Currency = CatalogText.Required(snapshot.Currency, 3, nameof(snapshot)).ToUpperInvariant();
        SyncIndexation = syncIndexation;
        LastSyncedAt = syncedAt;
    }

    /// <summary>Applies an indexation to the committed amount.</summary>
    /// <param name="committedAmount">The indexed committed amount.</param>
    /// <param name="syncedAt">The UTC instant.</param>
    public void Reprice(decimal committedAmount, DateTime syncedAt)
    {
        CommittedAmount = Math.Round(committedAmount, ClmContractAgreement.AmountScale, MidpointRounding.AwayFromZero);
        LastSyncedAt = syncedAt;
    }
}

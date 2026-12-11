// <copyright file="ContractStatusChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// One change of the status of a contract, kept in its history (Laravel "ContractStatusChange", table "contract_status_changes").
/// </summary>
public sealed class ContractStatusChange : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>The longest status.</summary>
    public const int StatusMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractStatusChange"/> class.
    /// </summary>
    /// <param name="contractKind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="fromStatus">The status before the change, or null.</param>
    /// <param name="toStatus">The status after the change.</param>
    /// <param name="reason">Why, or null.</param>
    /// <param name="changedBy">The user who changed it, or null.</param>
    public ContractStatusChange(string contractKind, Guid contractId, string? fromStatus, string toStatus, string? reason, Guid? changedBy)
    {
        ContractKind = CatalogText.Required(contractKind, ContractAlert.ContractKindMaxLength, nameof(contractKind));
        ContractId = contractId;
        FromStatus = fromStatus;
        ToStatus = CatalogText.Required(toStatus, StatusMaxLength, nameof(toStatus));
        Reason = CatalogText.Optional(reason, ReasonMaxLength, nameof(reason));
        ChangedBy = changedBy;
    }

    private ContractStatusChange()
    {
        ContractKind = string.Empty;
        ToStatus = string.Empty;
    }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract: customer or supplier.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the status before the change.</summary>
    public string? FromStatus { get; }

    /// <summary>Gets the status after the change.</summary>
    public string ToStatus { get; }

    /// <summary>Gets why the status changed.</summary>
    public string? Reason { get; }

    /// <summary>Gets the user who changed it; none when a job did.</summary>
    public Guid? ChangedBy { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

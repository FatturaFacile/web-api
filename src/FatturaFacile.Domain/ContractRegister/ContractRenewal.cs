// <copyright file="ContractRenewal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// One renewal of a contract: the end date before and after (Laravel "ContractRenewal", table "contract_renewals").
/// </summary>
public sealed class ContractRenewal : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The mode of a renewal asked for by a person.</summary>
    public const string ManualMode = "manual";

    /// <summary>The longest mode.</summary>
    public const int ModeMaxLength = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractRenewal"/> class.
    /// </summary>
    /// <param name="contractKind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="previousEndDate">The end date before the renewal.</param>
    /// <param name="newEndDate">The end date after the renewal.</param>
    /// <param name="mode">How it was renewed: manual or automatic.</param>
    /// <param name="renewedBy">The user who renewed it, or null.</param>
    public ContractRenewal(string contractKind, Guid contractId, DateOnly previousEndDate, DateOnly newEndDate, string mode, Guid? renewedBy)
    {
        ContractKind = CatalogText.Required(contractKind, ContractAlert.ContractKindMaxLength, nameof(contractKind));
        ContractId = contractId;
        PreviousEndDate = previousEndDate;
        NewEndDate = newEndDate;
        Mode = CatalogText.Required(mode, ModeMaxLength, nameof(mode));
        RenewedBy = renewedBy;
    }

    private ContractRenewal()
    {
        ContractKind = string.Empty;
        Mode = string.Empty;
    }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract: customer or supplier.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the end date before the renewal.</summary>
    public DateOnly PreviousEndDate { get; }

    /// <summary>Gets the end date after the renewal.</summary>
    public DateOnly NewEndDate { get; }

    /// <summary>Gets how the contract was renewed.</summary>
    public string Mode { get; }

    /// <summary>Gets the user who renewed it.</summary>
    public Guid? RenewedBy { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

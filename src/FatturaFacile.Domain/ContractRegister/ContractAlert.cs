// <copyright file="ContractAlert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// An alert a contract raised (table "contract_alerts"): a notice deadline or an end date that comes close. The jobs that raise
/// alerts are not ported yet; the register lists them and lets a person acknowledge them.
/// </summary>
public sealed class ContractAlert : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest alert type.</summary>
    public const int TypeMaxLength = 40;

    /// <summary>The longest contract kind.</summary>
    public const int ContractKindMaxLength = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractAlert"/> class.
    /// </summary>
    /// <param name="contractKind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="alertType">The kind of alert, for example "notice_deadline".</param>
    /// <param name="dueOn">The day the alert is about.</param>
    public ContractAlert(string contractKind, Guid contractId, string alertType, DateOnly dueOn)
    {
        ContractKind = CatalogText.Required(contractKind, ContractKindMaxLength, nameof(contractKind));
        ContractId = contractId;
        AlertType = CatalogText.Required(alertType, TypeMaxLength, nameof(alertType));
        DueOn = dueOn;
        Status = ContractAlertStatuses.Open;
    }

    /// <summary>Initializes a new instance of the <see cref="ContractAlert"/> class for the persistence layer.</summary>
    private ContractAlert()
    {
        ContractKind = string.Empty;
        AlertType = string.Empty;
        Status = ContractAlertStatuses.Open;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract: customer or supplier.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the kind of alert.</summary>
    public string AlertType { get; }

    /// <summary>Gets the day the alert is about.</summary>
    public DateOnly DueOn { get; }

    /// <summary>Gets the state, see <see cref="ContractAlertStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the user who acknowledged the alert.</summary>
    public Guid? AcknowledgedBy { get; private set; }

    /// <summary>Gets when the alert was acknowledged.</summary>
    public DateTime? AcknowledgedAt { get; private set; }

    /// <summary>Gets a value indicating whether the alert was acknowledged.</summary>
    public bool IsAcknowledged => string.Equals(Status, ContractAlertStatuses.Acknowledged, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Acknowledges the alert; acknowledging it again keeps the person and the moment of the last time (the legacy "update").</summary>
    /// <param name="by">The user, or null.</param>
    /// <param name="at">The moment.</param>
    public void Acknowledge(Guid? by, DateTime at)
    {
        Status = ContractAlertStatuses.Acknowledged;
        AcknowledgedBy = by;
        AcknowledgedAt = at;
    }
}

// <copyright file="TaxPain001Export.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A pain.001 payment order of a Swiss schedule ("tpc_pain001_exports").</summary>
public sealed class TaxPain001Export : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the schedule.</summary>
    public Guid ScheduleId { get; set; }

    /// <summary>Gets or sets the message identifier.</summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>Gets or sets the schema version.</summary>
    public string SchemaVersion { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of transactions.</summary>
    public int TransactionsCount { get; set; }

    /// <summary>Gets or sets the control sum.</summary>
    public decimal ControlSum { get; set; }

    /// <summary>Gets or sets the installments paid, as JSON.</summary>
    public string InstallmentIds { get; set; } = "[]";

    /// <summary>Gets or sets the XML.</summary>
    public string XmlContent { get; set; } = string.Empty;

    /// <summary>Gets or sets the hash of the XML.</summary>
    public string XmlHash { get; set; } = string.Empty;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

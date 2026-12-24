// <copyright file="PayrollLegalParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The legal figures of a topic (a contribution, a tax) in a calendar year, with the source they come from; a row without a company is shared and read only.</summary>
public sealed class PayrollLegalParameter : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the topic (see <see cref="PayrollLegalTopics"/>).</summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the figures as a JSON object of numbers by name.</summary>
    public string Parameters { get; set; } = "{}";

    /// <summary>Gets or sets the law, the circular or the notice the figures come from.</summary>
    public string Source { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

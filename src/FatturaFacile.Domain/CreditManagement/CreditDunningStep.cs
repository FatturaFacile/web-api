// <copyright file="CreditDunningStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>
/// One step of a dunning strategy: what to do and how many days after the due date it becomes due; the Laravel table
/// "credit_dunning_steps".
/// </summary>
public sealed class CreditDunningStep : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the strategy.</summary>
    public Guid StrategyId { get; set; }

    /// <summary>Gets or sets the position of the step in the strategy, from 1.</summary>
    public int StepOrder { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the days after the due date the step becomes due.</summary>
    public int DaysAfterDue { get; set; }

    /// <summary>Gets or sets the channel, one of <see cref="CreditDunningChannels"/>.</summary>
    public string Channel { get; set; } = CreditDunningChannels.Email;

    /// <summary>Gets or sets the key of the message template.</summary>
    public string? TemplateKey { get; set; }

    /// <summary>Gets or sets the fee charged to the customer at the step.</summary>
    public decimal FeeAmount { get; set; }

    /// <summary>Gets or sets a value indicating whether the step escalates the case.</summary>
    public bool Escalates { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

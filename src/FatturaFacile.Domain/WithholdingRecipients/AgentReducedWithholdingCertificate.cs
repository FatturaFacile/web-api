// <copyright file="AgentReducedWithholdingCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>The annual declaration of an agent that lowers the withholding base to 20% ("fiscal_agent_reduced_withholding_certs").</summary>
public sealed class AgentReducedWithholdingCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the recipient.</summary>
    public Guid RecipientProfileId { get; set; }

    /// <summary>Gets or sets the year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the day of receipt.</summary>
    public DateOnly ReceivedOn { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly ValidTo { get; set; }

    /// <summary>Gets or sets the PEC message identifier.</summary>
    public string? PecMessageId { get; set; }

    /// <summary>Gets or sets the PEC archive reference.</summary>
    public string? PecArchiveReference { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

// <copyright file="CampaignRecipientList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>
/// The recipient list of a mail merge campaign (table "comm_campaign_lists"). A campaign has at most one row, replaced in
/// place so that no earlier list of personal data is kept.
/// </summary>
public sealed class CampaignRecipientList : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the campaign.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the merge fields as a JSON array of name and header.</summary>
    public string Columns { get; set; } = "[]";

    /// <summary>Gets or sets the name of the field that holds the e-mail address.</summary>
    public string EmailColumn { get; set; } = string.Empty;

    /// <summary>Gets or sets the recipients as a JSON array of the values of each, in the order of the fields.</summary>
    public string Entries { get; set; } = "[]";

    /// <summary>Gets or sets the number of recipients.</summary>
    public int EntryCount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

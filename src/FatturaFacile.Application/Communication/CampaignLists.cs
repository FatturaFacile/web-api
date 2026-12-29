// <copyright file="CampaignLists.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>Reads and replaces the recipient lists of campaigns; the caller saves.</summary>
/// <param name="lists">The lists.</param>
public sealed class CampaignLists(IRepository<CampaignRecipientList> lists)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>Gets the list of a campaign.</summary>
    /// <param name="campaignId">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list, or <see langword="null"/> when the campaign has none.</returns>
    public async Task<CampaignListContent?> FindAsync(Guid campaignId, CancellationToken cancellationToken)
    {
        var row = await RowAsync(campaignId, cancellationToken).ConfigureAwait(false);
        return row is null || row.EntryCount == 0
            ? null
            : new CampaignListContent(
                JsonSerializer.Deserialize<List<CampaignListColumn>>(row.Columns, Options) ?? [],
                row.EmailColumn,
                [.. JsonSerializer.Deserialize<List<List<string>>>(row.Entries, Options) ?? []]);
    }

    /// <summary>Gets the list a campaign must have.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The campaign has no list.</exception>
    public Task<CampaignListContent> RequireAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return RequireCoreAsync(campaign, cancellationToken);
    }

    /// <summary>
    /// Refuses to send a list campaign whose text names a field that does not exist, which would reach the recipients as
    /// written. Segment campaigns are not checked.
    /// </summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The campaign cannot be sent.</exception>
    public Task EnsureSendableAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return EnsureSendableCoreAsync(campaign, cancellationToken);
    }

    /// <summary>Stores the list of a campaign in place of the earlier one.</summary>
    /// <param name="campaignId">The campaign.</param>
    /// <param name="list">The list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplaceAsync(Guid campaignId, CampaignListParse list, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        return ReplaceCoreAsync(campaignId, list, cancellationToken);
    }

    /// <summary>Empties the list of a campaign, so that its personal data is gone.</summary>
    /// <param name="campaignId">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ClearAsync(Guid campaignId, CancellationToken cancellationToken)
    {
        var row = await RowAsync(campaignId, cancellationToken).ConfigureAwait(false);
        if (row is not null)
        {
            row.Columns = "[]";
            row.EmailColumn = string.Empty;
            row.Entries = "[]";
            row.EntryCount = 0;
        }
    }

    private async Task<CampaignListContent> RequireCoreAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        var content = string.Equals(campaign.AudienceSource, CampaignAudienceSources.List, StringComparison.Ordinal)
            ? await FindAsync(campaign.Id, cancellationToken).ConfigureAwait(false)
            : null;
        return content ?? throw CommunicationErrors.ListRequired();
    }

    private async Task EnsureSendableCoreAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        if (string.Equals(campaign.AudienceSource, CampaignAudienceSources.List, StringComparison.Ordinal))
        {
            var content = await RequireAsync(campaign, cancellationToken).ConfigureAwait(false);
            CampaignMessage.EnsurePlaceholders(campaign, content.Columns);
        }
        else if (string.Equals(campaign.Purpose, CampaignPurposes.Service, StringComparison.Ordinal))
        {
            throw CommunicationErrors.ServiceNeedsList();
        }
    }

    private async Task ReplaceCoreAsync(Guid campaignId, CampaignListParse list, CancellationToken cancellationToken)
    {
        var row = await RowAsync(campaignId, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = new CampaignRecipientList { CampaignId = campaignId };
            await lists.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        row.Columns = JsonSerializer.Serialize(list.Columns, Options);
        row.EmailColumn = list.EmailColumn;
        row.Entries = JsonSerializer.Serialize(list.Rows, Options);
        row.EntryCount = list.Rows.Count;
    }

    private async Task<CampaignRecipientList?> RowAsync(Guid campaignId, CancellationToken cancellationToken)
    {
        // Reads are untracked: the tracked row is loaded by its identifier so that changes are saved.
        var found = await lists.ListAsync(l => l.CampaignId == campaignId && l.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : await lists.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
    }
}

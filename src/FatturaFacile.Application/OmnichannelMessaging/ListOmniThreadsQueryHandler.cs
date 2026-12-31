// <copyright file="ListOmniThreadsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ListOmniThreadsQuery"/>.</summary>
/// <param name="threads">The conversations.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="rules">The conversation rules.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="user">The signed-in user.</param>
public sealed class ListOmniThreadsQueryHandler(IRepository<OmniConversationThread> threads, IRepository<Contact> contacts, OmniThreads rules, IGridQuery grid, ICurrentUserService user)
    : IRequestHandler<ListOmniThreadsQuery, GridResult<OmniThreadDto>>
{
    private static readonly GridColumnMap<OmniConversationThread> Columns = new GridColumnMap<OmniConversationThread>()
        .Add("id", t => t.Id)
        .Add("status", t => t.Status)
        .Add("preferred_channel", t => t.PreferredChannel)
        .Add("assigned_user_id", t => t.AssignedUserId)
        .Add("linked_entity_type", t => t.LinkedEntityType)
        .Add("unread_count", t => t.UnreadCount)
        .Add("last_message_at", t => t.LastMessageAt)
        .Add("created_at", t => t.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OmniThreadDto>> Handle(ListOmniThreadsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<OmniConversationThread> Filter(IQueryable<OmniConversationThread> source, ListOmniThreadsQuery request)
    {
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(t => t.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.ChannelType))
        {
            var types = OmniChannelTypes.All
                .Where(t => string.Equals(t, request.ChannelType, StringComparison.Ordinal) || string.Equals(OmniChannelTypes.Family(t), request.ChannelType, StringComparison.Ordinal))
                .ToArray();
            source = source.Where(t => types.Contains(t.PreferredChannel));
        }

        if (!string.IsNullOrEmpty(request.LinkedEntityType))
        {
            source = source.Where(t => t.LinkedEntityType == request.LinkedEntityType);
        }

        if (request.LinkedEntityId is { } entity)
        {
            source = source.Where(t => t.LinkedEntityId == entity);
        }

        return request.ContactId is { } contact ? source.Where(t => t.ContactId == contact) : source;
    }

    private async Task<GridResult<OmniThreadDto>> HandleCoreAsync(ListOmniThreadsQuery request, CancellationToken cancellationToken)
    {
        var source = Search(Assignee(Filter(threads.Query(), request), request.Assigned), request.Search)
            .OrderByDescending(t => t.LastMessageAt != null)
            .ThenByDescending(t => t.LastMessageAt)
            .ThenByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OmniThreadDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<OmniThreadDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }

    private IQueryable<OmniConversationThread> Assignee(IQueryable<OmniConversationThread> source, string? assigned)
    {
        if (string.Equals(assigned, "unassigned", StringComparison.Ordinal))
        {
            return source.Where(t => t.AssignedUserId == null);
        }

        var other = Guid.TryParse(assigned, out var parsed) ? parsed : (Guid?)null;
        var operatorId = string.Equals(assigned, "mine", StringComparison.Ordinal) ? user.UserId ?? Guid.Empty : other;
        return operatorId is { } id ? source.Where(t => t.AssignedUserId == id) : source;
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private IQueryable<OmniConversationThread> Search(IQueryable<OmniConversationThread> source, string? sought)
    {
        if (string.IsNullOrWhiteSpace(sought))
        {
            return source;
        }

        var term = sought.Trim().ToLowerInvariant();
        var matching = contacts.Query()
            .Where(c => (c.CompanyName ?? string.Empty).ToLower().Contains(term)
                || ((c.FirstName ?? string.Empty) + " " + (c.LastName ?? string.Empty)).ToLower().Contains(term))
            .Select(c => (Guid?)c.Id);
        return source.Where(t => (t.RecipientPhoneE164 ?? string.Empty).Contains(term)
            || (t.RecipientTelegramChatId ?? string.Empty).ToLower().Contains(term)
            || matching.Contains(t.ContactId));
    }
}

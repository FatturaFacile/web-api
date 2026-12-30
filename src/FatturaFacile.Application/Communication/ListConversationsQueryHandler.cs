// <copyright file="ListConversationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListConversationsQuery"/>.</summary>
/// <param name="conversations">The conversations.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="rules">The inbox rules.</param>
public sealed class ListConversationsQueryHandler(IRepository<CommunicationConversation> conversations, IGridQuery grid, CommunicationConversations rules) : IRequestHandler<ListConversationsQuery, GridResult<ConversationDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<CommunicationConversation> Columns = new GridColumnMap<CommunicationConversation>()
        .Add("id", c => c.Id)
        .Add("channel", c => c.Channel)
        .Add("counterparty_address", c => c.CounterpartyAddress)
        .Add("counterparty_name", c => c.CounterpartyName)
        .Add("subject", c => c.Subject)
        .Add("status", c => c.Status)
        .Add("unread_count", c => c.UnreadCount)
        .Add("last_message_at", c => c.LastMessageAt)
        .Add("created_at", c => c.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ConversationDto>> Handle(ListConversationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ConversationDto>> HandleCoreAsync(ListConversationsQuery request, CancellationToken cancellationToken)
    {
        var source = conversations.Query().Where(c => c.DeletedAt == null);
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(c => c.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Channel))
        {
            source = source.Where(c => c.Channel == request.Channel);
        }

        if (string.Equals(request.AssignedTo, ListConversationsQueryValidator.Unassigned, StringComparison.Ordinal))
        {
            source = source.Where(c => c.AssignedTo == null);
        }
        else if (Guid.TryParse(request.AssignedTo, out var assignee))
        {
            source = source.Where(c => c.AssignedTo == assignee);
        }

        if (ListConversationsQueryValidator.IsTrue(request.Unread))
        {
            source = source.Where(c => c.UnreadCount > 0);
        }

        var ordered = source.OrderByDescending(c => c.LastMessageAt).ThenByDescending(c => c.Id);
        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(ordered, Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<ConversationDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ConversationDto>([.. page.Items.Select(rules.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}

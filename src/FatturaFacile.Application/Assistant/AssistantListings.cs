// <copyright file="AssistantListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Assistant;

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Grid column mappings for the Assistant module listings.
/// </summary>
public static class AssistantListings
{
    /// <summary>
    /// Gets the grid column map for <see cref="AssistantQuestionLog"/>.
    /// </summary>
    public static GridColumnMap<AssistantQuestionLog> Logs { get; } = new GridColumnMap<AssistantQuestionLog>()
        .Add("id", x => x.Id)
        .Add("user_id", x => x.UserId)
        .Add("role", x => x.Role)
        .Add("question", x => x.Question)
        .Add("resolver", x => x.Resolver)
        .Add("query_key", x => x.QueryKey)
        .Add("outcome", x => x.Outcome)
        .Add("row_count", x => x.RowCount)
        .Add("thread_id", x => x.ThreadId)
        .Add("feedback", x => x.Feedback)
        .Add("created_at", x => x.CreatedAt);
}

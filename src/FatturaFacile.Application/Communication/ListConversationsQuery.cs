// <copyright file="ListConversationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the conversations, latest activity first.</summary>
/// <param name="Grid">The grid part.</param>
/// <param name="Status">Only in this state.</param>
/// <param name="Channel">Only of this channel.</param>
/// <param name="AssignedTo">Only of this member, or "none" for the unassigned.</param>
/// <param name="Unread">Only with unread messages when true.</param>
public sealed record ListConversationsQuery(GridRequest Grid, string? Status, string? Channel, string? AssignedTo, string? Unread)
    : IRequest<GridResult<ConversationDto>>;

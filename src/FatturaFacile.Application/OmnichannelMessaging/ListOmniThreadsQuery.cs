// <copyright file="ListOmniThreadsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The conversations of the inbox, newest activity first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListOmniThreadsQuery(GridRequest Grid) : IRequest<GridResult<OmniThreadDto>>
{
    /// <summary>Gets the state filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the channel type or family filter.</summary>
    public string? ChannelType { get; init; }

    /// <summary>Gets the operator filter: all, unassigned, mine or a user.</summary>
    public string? Assigned { get; init; }

    /// <summary>Gets the linked record type filter.</summary>
    public string? LinkedEntityType { get; init; }

    /// <summary>Gets the linked record filter.</summary>
    public Guid? LinkedEntityId { get; init; }

    /// <summary>Gets the contact filter.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the term searched in number, chat and contact name.</summary>
    public string? Search { get; init; }
}

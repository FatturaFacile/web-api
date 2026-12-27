// <copyright file="OmniThreadListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The query filters of the conversation list.</summary>
public sealed class OmniThreadListFilter
{
    /// <summary>Gets the state to keep.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets the channel type or family to keep.</summary>
    [FromQuery(Name = "channel_type")]
    public string? ChannelType { get; init; }

    /// <summary>Gets all, unassigned, mine or a user.</summary>
    [FromQuery(Name = "assigned")]
    public string? Assigned { get; init; }

    /// <summary>Gets the type of the linked record.</summary>
    [FromQuery(Name = "linked_entity_type")]
    public string? LinkedEntityType { get; init; }

    /// <summary>Gets the linked record.</summary>
    [FromQuery(Name = "linked_entity_id")]
    public Guid? LinkedEntityId { get; init; }

    /// <summary>Gets the contact.</summary>
    [FromQuery(Name = "contact_id")]
    public Guid? ContactId { get; init; }

    /// <summary>Gets the text searched in number, chat and contact name.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; init; }
}

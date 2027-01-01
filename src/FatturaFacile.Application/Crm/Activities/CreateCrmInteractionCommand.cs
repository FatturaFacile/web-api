// <copyright file="CreateCrmInteractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Records an interaction that already happened with a contact.</summary>
public sealed record CreateCrmInteractionCommand : ICommand<CrmActivityDto>, ITransactionalRequest
{
    /// <summary>Gets the contact id.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string? Outcome { get; init; }

    /// <summary>Gets the duration minutes.</summary>
    public int? DurationMinutes { get; init; }

    /// <summary>Gets the location.</summary>
    public string? Location { get; init; }

    /// <summary>Gets the occurred at.</summary>
    public DateTime? OccurredAt { get; init; }
}

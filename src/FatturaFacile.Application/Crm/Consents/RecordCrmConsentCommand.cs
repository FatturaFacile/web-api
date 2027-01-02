// <copyright file="RecordCrmConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>Records a consent grant or withdrawal.</summary>
public sealed record RecordCrmConsentCommand : ICommand<CrmConsentDto>, ITransactionalRequest
{
    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the lead.</summary>
    public Guid? LeadId { get; init; }

    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets the purpose.</summary>
    public string? Purpose { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the source.</summary>
    public string? Source { get; init; }

    /// <summary>Gets when it was given.</summary>
    public DateTime? CapturedAt { get; init; }

    /// <summary>Gets the evidence.</summary>
    public string? Evidence { get; init; }

    /// <summary>Gets the address the request came from, set by the server.</summary>
    public string? IpAddress { get; init; }
}

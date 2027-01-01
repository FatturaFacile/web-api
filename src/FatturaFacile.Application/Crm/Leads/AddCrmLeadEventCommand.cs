// <copyright file="AddCrmLeadEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Records something a lead did.</summary>
public sealed record AddCrmLeadEventCommand : ICommand<CrmLeadEventResultDto>, ITransactionalRequest
{
    /// <summary>Gets the lead.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime? OccurredAt { get; init; }

    /// <summary>Gets the details.</summary>
    public JsonElement? Metadata { get; init; }

    /// <summary>Gets the identifier of the sender.</summary>
    public string? ExternalId { get; init; }
}

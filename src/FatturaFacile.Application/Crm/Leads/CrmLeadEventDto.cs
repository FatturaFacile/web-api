// <copyright file="CrmLeadEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>One thing a lead did.</summary>
public sealed class CrmLeadEventDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the lead.</summary>
    public Guid LeadId { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets when it happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the details.</summary>
    public JsonElement? Metadata { get; set; }

    /// <summary>Gets or sets the identifier of the sender.</summary>
    public string? ExternalId { get; set; }

    /// <summary>Gets or sets when it was recorded.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Builds the answer of an event.</summary>
    /// <param name="entry">The event.</param>
    /// <returns>The answer.</returns>
    public static CrmLeadEventDto From(CrmLeadActivityEvent entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new CrmLeadEventDto
        {
            Id = entry.Id,
            LeadId = entry.LeadId,
            Type = entry.Type,
            OccurredAt = entry.OccurredAt,
            Metadata = string.IsNullOrEmpty(entry.Metadata) ? null : JsonSerializer.Deserialize<JsonElement>(entry.Metadata),
            ExternalId = entry.ExternalId,
            CreatedAt = entry.CreatedAt,
        };
    }
}

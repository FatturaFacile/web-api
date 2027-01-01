// <copyright file="CrmLeadSourceDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>A lead source; the secrets are only present in the answer that creates them.</summary>
public sealed record CrmLeadSourceDetailDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether deliveries are accepted.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the address of lead deliveries.</summary>
    public string? WebhookUrl { get; init; }

    /// <summary>Gets the address of behaviour deliveries.</summary>
    public string? EventsWebhookUrl { get; init; }

    /// <summary>Gets a value indicating whether a signing secret exists.</summary>
    public bool HasWebhookSecret { get; init; }

    /// <summary>Gets the first characters of the API key.</summary>
    public string? ApiKeyPrefix { get; init; }

    /// <summary>Gets the last delivery.</summary>
    public DateTime? LastReceivedAt { get; init; }

    /// <summary>Gets the allowed origins.</summary>
    public IReadOnlyList<string> AllowedOrigins { get; init; } = [];

    /// <summary>Gets the field mapping.</summary>
    public IReadOnlyDictionary<string, string> FieldMapping { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the default product line.</summary>
    public string? DefaultProductLine { get; init; }

    /// <summary>Gets the new signing secret.</summary>
    public string? WebhookSecret { get; init; }

    /// <summary>Gets the new API key.</summary>
    public string? ApiKey { get; init; }

    /// <summary>Builds the answer of a source.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The answer.</returns>
    public static CrmLeadSourceDetailDto From(CrmLeadSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new CrmLeadSourceDetailDto
        {
            Id = source.Id,
            Code = source.Code,
            Name = source.Name,
            Type = source.Type,
            IsActive = source.IsActive,
            HasWebhookSecret = !string.IsNullOrEmpty(source.WebhookSecret),
            ApiKeyPrefix = source.ApiKeyPrefix,
            LastReceivedAt = source.LastReceivedAt,
            AllowedOrigins = string.IsNullOrEmpty(source.AllowedOrigins) ? [] : JsonSerializer.Deserialize<List<string>>(source.AllowedOrigins) ?? [],
            FieldMapping = CrmFieldMap.Read(source.FieldMapping),
            DefaultProductLine = source.DefaultProductLine,
        };
    }
}

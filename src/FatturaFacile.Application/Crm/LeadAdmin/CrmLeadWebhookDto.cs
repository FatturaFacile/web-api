// <copyright file="CrmLeadWebhookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>A public web-to-lead address; the secret is only present in the answer that creates it.</summary>
public sealed record CrmLeadWebhookDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the address.</summary>
    public string? Url { get; init; }

    /// <summary>Gets the token of the address.</summary>
    public string Token { get; init; } = string.Empty;

    /// <summary>Gets the source of the captured leads.</summary>
    public Guid? LeadSourceId { get; init; }

    /// <summary>Gets the treatment of duplicates.</summary>
    public string DuplicateStrategy { get; init; } = string.Empty;

    /// <summary>Gets the field mapping.</summary>
    public IReadOnlyDictionary<string, string>? FieldMap { get; init; }

    /// <summary>Gets a value indicating whether deliveries are accepted.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the accepted deliveries.</summary>
    public int ReceivedCount { get; init; }

    /// <summary>Gets the last delivery.</summary>
    public DateTime? LastReceivedAt { get; init; }

    /// <summary>Gets the new secret.</summary>
    public string? Secret { get; init; }

    /// <summary>Builds the answer of an address.</summary>
    /// <param name="endpoint">The address.</param>
    /// <returns>The answer.</returns>
    public static CrmLeadWebhookDto From(CrmLeadWebhookEndpoint endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return new CrmLeadWebhookDto
        {
            Id = endpoint.Id,
            Name = endpoint.Name,
            Provider = endpoint.Provider,
            Token = endpoint.Token,
            LeadSourceId = endpoint.LeadSourceId,
            DuplicateStrategy = endpoint.DuplicateStrategy,
            FieldMap = endpoint.FieldMap is null ? null : CrmFieldMap.Read(endpoint.FieldMap),
            IsActive = endpoint.IsActive,
            ReceivedCount = endpoint.ReceivedCount,
            LastReceivedAt = endpoint.LastReceivedAt,
        };
    }
}

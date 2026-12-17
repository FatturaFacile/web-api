// <copyright file="DocumentTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Appends the events of a document to its audit trail.</summary>
public static class DocumentTrail
{
    /// <summary>Appends an event.</summary>
    /// <param name="document">The document.</param>
    /// <param name="change">The event.</param>
    /// <param name="userId">The user.</param>
    /// <param name="at">The time.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="version">The stored version, when a file was added.</param>
    public static void Append(TechnicalDocument document, string change, Guid? userId, DateTime at, string? comment = null, TechnicalDocumentVersion? version = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        var trail = string.IsNullOrWhiteSpace(document.AuditTrailJson) ? [] : JsonNode.Parse(document.AuditTrailJson)!.AsArray();
        var entry = new JsonObject
        {
            ["event"] = change,
            ["user_id"] = userId?.ToString(),
            ["at"] = JsonSerializer.SerializeToNode(DateTime.SpecifyKind(at, DateTimeKind.Utc)),
            ["comment"] = comment,
        };
        if (version is not null)
        {
            entry["version"] = version.Version;
            entry["checksum"] = version.ChecksumSha256;
        }

        trail.Add((JsonNode)entry);
        document.AuditTrailJson = trail.ToJsonString();
    }
}

// <copyright file="ReportingFeedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.DataExport;

/// <summary>A page of the reporting feed, in an OData-like shape.</summary>
public sealed record ReportingFeedDto
{
    /// <summary>Gets the rows of the whole dataset.</summary>
    [JsonPropertyName("@odata.count")]
    public required int Count { get; init; }

    /// <summary>Gets the rows of the page.</summary>
    [JsonPropertyName("value")]
    public required IReadOnlyList<IReadOnlyDictionary<string, object?>> Value { get; init; }

    /// <summary>Gets the link of the next page.</summary>
    [JsonPropertyName("@odata.nextLink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NextLink { get; init; }
}

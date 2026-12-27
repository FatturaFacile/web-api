// <copyright file="ErrorBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The errors of one hour or day.</summary>
public sealed record ErrorBucketDto
{
    /// <summary>Gets the start of the bucket.</summary>
    public string Bucket { get; init; } = string.Empty;

    /// <summary>Gets the client errors.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("http_4xx")]
    public int Http4xx { get; init; }

    /// <summary>Gets the server errors.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("http_5xx")]
    public int Http5xx { get; init; }

    /// <summary>Gets the slow queries.</summary>
    public int SlowQueries { get; init; }

    /// <summary>Gets the failed jobs.</summary>
    public int FailedJobs { get; init; }
}

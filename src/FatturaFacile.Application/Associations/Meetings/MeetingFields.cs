// <copyright file="MeetingFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>The data of a meeting sent by the caller; only the values that were sent change.</summary>
public sealed class MeetingFields
{
    private readonly List<string> _provided = [];

    /// <summary>Gets or sets the body: assembly, board or other.</summary>
    [JsonPropertyName("body")]
    public string? Body
    {
        get;
        set => field = Track(value, nameof(Body));
    }

    /// <summary>Gets or sets the name of another body.</summary>
    [JsonPropertyName("body_name")]
    public string? BodyName
    {
        get;
        set => field = Track(value, nameof(BodyName));
    }

    /// <summary>Gets or sets the title.</summary>
    [JsonPropertyName("title")]
    public string? Title
    {
        get;
        set => field = Track(value, nameof(Title));
    }

    /// <summary>Gets or sets the subject.</summary>
    [JsonPropertyName("subject")]
    public string? Subject
    {
        get;
        set => field = Track(value, nameof(Subject));
    }

    /// <summary>Gets or sets the first call.</summary>
    [JsonPropertyName("scheduled_at")]
    public DateTime? ScheduledAt
    {
        get;
        set => field = Track(value, nameof(ScheduledAt));
    }

    /// <summary>Gets or sets the second call.</summary>
    [JsonPropertyName("second_call_at")]
    public DateTime? SecondCallAt
    {
        get;
        set => field = Track(value, nameof(SecondCallAt));
    }

    /// <summary>Gets or sets the place.</summary>
    [JsonPropertyName("location")]
    public string? Location
    {
        get;
        set => field = Track(value, nameof(Location));
    }

    /// <summary>Gets or sets the online address.</summary>
    [JsonPropertyName("online_url")]
    public string? OnlineUrl
    {
        get;
        set => field = Track(value, nameof(OnlineUrl));
    }

    /// <summary>Gets or sets the quorum of the first call.</summary>
    [JsonPropertyName("first_call_quorum_percent")]
    public decimal? FirstCallQuorumPercent
    {
        get;
        set => field = Track(value, nameof(FirstCallQuorumPercent));
    }

    /// <summary>Gets or sets the quorum of the second call.</summary>
    [JsonPropertyName("second_call_quorum_percent")]
    public decimal? SecondCallQuorumPercent
    {
        get;
        set => field = Track(value, nameof(SecondCallQuorumPercent));
    }

    /// <summary>Gets or sets whether proxies are accepted.</summary>
    [JsonPropertyName("proxies_allowed")]
    public bool? ProxiesAllowed
    {
        get;
        set => field = Track(value, nameof(ProxiesAllowed));
    }

    /// <summary>Tells whether a value was sent.</summary>
    /// <param name="property">The property name.</param>
    /// <returns><see langword="true"/> when it was sent.</returns>
    public bool Has(string property) => _provided.Contains(property, StringComparer.Ordinal);

    private T Track<T>(T value, string property)
    {
        _provided.Add(property);
        return value;
    }
}

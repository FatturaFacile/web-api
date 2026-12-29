// <copyright file="MeetingQuorumDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Whether the quorum of a call is reached.</summary>
/// <param name="Call">first or second.</param>
/// <param name="Eligible">The people entitled to vote.</param>
/// <param name="Attending">Those present in person or online.</param>
/// <param name="Represented">Those represented by an attending proxy holder.</param>
/// <param name="Counted">Attending plus represented.</param>
/// <param name="RequiredPercent">The share required by the call.</param>
/// <param name="Required">The people required.</param>
/// <param name="Configured">Whether a share is set for the call.</param>
/// <param name="Reached">Whether the quorum is reached.</param>
public sealed record MeetingQuorumDto(
    [property: JsonPropertyName("call")] string Call,
    [property: JsonPropertyName("eligible")] int Eligible,
    [property: JsonPropertyName("attending")] int Attending,
    [property: JsonPropertyName("represented")] int Represented,
    [property: JsonPropertyName("counted")] int Counted,
    [property: JsonPropertyName("required_percent")] decimal? RequiredPercent,
    [property: JsonPropertyName("required")] int? Required,
    [property: JsonPropertyName("configured")] bool Configured,
    [property: JsonPropertyName("reached")] bool Reached);

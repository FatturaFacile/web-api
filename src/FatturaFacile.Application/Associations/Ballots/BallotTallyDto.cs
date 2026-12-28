// <copyright file="BallotTallyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>The counts and outcome of a ballot.</summary>
/// <param name="Eligible">The eligible voters.</param>
/// <param name="Voters">The people who voted.</param>
/// <param name="Counts">The votes per option.</param>
/// <param name="Outcome">approved, rejected or counted.</param>
/// <param name="ByPerson">The choice of each person; only for open ballots.</param>
public sealed record BallotTallyDto(
    [property: JsonPropertyName("eligible")] int Eligible,
    [property: JsonPropertyName("voters")] int Voters,
    [property: JsonPropertyName("counts")] IReadOnlyDictionary<string, int> Counts,
    [property: JsonPropertyName("outcome")] string Outcome,
    [property: JsonPropertyName("by_person")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyList<BallotVoteByPersonDto>? ByPerson);

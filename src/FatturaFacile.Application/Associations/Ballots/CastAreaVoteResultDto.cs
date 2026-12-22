// <copyright file="CastAreaVoteResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>
/// Confirmation returned after casting an online ballot vote.
/// </summary>
/// <param name="Recorded">Whether the vote was recorded.</param>
public sealed record CastAreaVoteResultDto([property: JsonPropertyName("recorded")] bool Recorded);

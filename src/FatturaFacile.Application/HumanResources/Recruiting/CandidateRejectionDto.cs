// <copyright file="CandidateRejectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Why a candidate was rejected.</summary>
public sealed record CandidateRejectionDto
{
    /// <summary>Gets the reason code.</summary>
    public string ReasonCode { get; init; } = string.Empty;

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}

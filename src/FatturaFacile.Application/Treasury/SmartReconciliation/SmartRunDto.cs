// <copyright file="SmartRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The counters of a run.</summary>
/// <param name="Proposed">The proposals made.</param>
/// <param name="Applied">The proposals booked.</param>
/// <param name="LinesWithoutProposal">The open lines without any.</param>
public sealed record SmartRunDto(
    [property: JsonPropertyName("proposed")] int Proposed,
    [property: JsonPropertyName("applied")] int Applied,
    [property: JsonPropertyName("lines_without_proposal")] int LinesWithoutProposal);

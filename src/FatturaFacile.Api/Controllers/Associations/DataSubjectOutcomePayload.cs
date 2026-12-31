// <copyright file="DataSubjectOutcomePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body that closes a data subject request.</summary>
/// <param name="Outcome">The answer given to the data subject.</param>
public sealed record DataSubjectOutcomePayload(
    [property: JsonPropertyName("outcome")] string? Outcome);

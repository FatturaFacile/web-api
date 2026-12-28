// <copyright file="SubmitEnrolmentResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>The answer to an application, the same for a new and for a known person.</summary>
/// <param name="TrackingCode">The tracking code.</param>
/// <param name="Received">Always true.</param>
public sealed record SubmitEnrolmentResultDto(
    [property: JsonPropertyName("tracking_code")] string TrackingCode,
    [property: JsonPropertyName("received")] bool Received);

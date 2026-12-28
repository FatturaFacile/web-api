// <copyright file="EnrolmentTrackingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>The state of an application.</summary>
/// <param name="Status">The status.</param>
public sealed record EnrolmentTrackingDto(
    [property: JsonPropertyName("status")] string Status);

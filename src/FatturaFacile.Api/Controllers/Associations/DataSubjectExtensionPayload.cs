// <copyright file="DataSubjectExtensionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body that extends the deadline of a data subject request.</summary>
/// <param name="Reason">Why two further months are needed.</param>
public sealed record DataSubjectExtensionPayload(
    [property: JsonPropertyName("reason")] string? Reason);

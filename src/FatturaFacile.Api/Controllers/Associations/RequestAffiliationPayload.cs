// <copyright file="RequestAffiliationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A request of affiliation.</summary>
/// <param name="AffiliationCode">The code the affiliate gave.</param>
public sealed record RequestAffiliationPayload([property: JsonPropertyName("affiliation_code")] string? AffiliationCode);

// <copyright file="AffiliationCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>The code a parent body needs to ask for affiliation.</summary>
/// <param name="AffiliationCode">The code.</param>
public sealed record AffiliationCodeDto([property: JsonPropertyName("affiliation_code")] string AffiliationCode);

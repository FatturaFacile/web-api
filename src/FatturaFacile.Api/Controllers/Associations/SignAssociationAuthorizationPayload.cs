// <copyright file="SignAssociationAuthorizationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Request payload for signing an authorization.</summary>
/// <param name="SignedName">The name typed by the guardian.</param>
public sealed record SignAssociationAuthorizationPayload([property: JsonPropertyName("signed_name")] string? SignedName);

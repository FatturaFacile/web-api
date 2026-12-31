// <copyright file="MembershipReasonPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Why a membership is suspended or ended.</summary>
/// <param name="Reason">The reason.</param>
public sealed record MembershipReasonPayload([property: JsonPropertyName("reason")] string? Reason);

// <copyright file="PortalAuthVerifyResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Result of POST /api/v1/portal/auth/verify: either "otp_required" or "authenticated" with a bearer session token.
/// </summary>
/// <param name="Status">The verification status ("otp_required" or "authenticated").</param>
/// <param name="Token">The bearer session token when authenticated.</param>
/// <param name="TokenType">The token type ("Bearer") when authenticated.</param>
/// <param name="Abilities">The granted portal abilities when authenticated.</param>
/// <param name="ExpiresAt">When the session expires when authenticated.</param>
/// <param name="Customer">The customer summary when authenticated.</param>
public sealed record PortalAuthVerifyResultDto(
    string Status,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Token = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? TokenType = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<string>? Abilities = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateTime? ExpiresAt = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] PortalCustomerDto? Customer = null);

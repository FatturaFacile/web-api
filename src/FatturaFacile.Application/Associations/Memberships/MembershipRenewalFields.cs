// <copyright file="MembershipRenewalFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>The values of a renewal.</summary>
/// <param name="YearId">The following year.</param>
/// <param name="MembershipTypeId">Another type; the current one when absent.</param>
/// <param name="Activate">Whether to activate at once; true when absent.</param>
public sealed record MembershipRenewalFields(
    [property: JsonPropertyName("year_id")] string? YearId,
    [property: JsonPropertyName("membership_type_id")] string? MembershipTypeId,
    [property: JsonPropertyName("activate")] bool? Activate);

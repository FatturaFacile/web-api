// <copyright file="PreviewAssociationFeeCampaignPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The criteria of a fee run preview.</summary>
/// <param name="FiscalYear">The year.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="MembershipTypeIds">The membership types to charge.</param>
public sealed record PreviewAssociationFeeCampaignPayload(
    [property: JsonPropertyName("fiscal_year")] int? FiscalYear,
    [property: JsonPropertyName("due_date")] DateOnly? DueDate,
    [property: JsonPropertyName("membership_type_ids")] IReadOnlyList<Guid>? MembershipTypeIds);

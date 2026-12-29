// <copyright file="RegistryTypeAssignmentFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>The values of a registry type assignment.</summary>
/// <param name="RegistryTypeId">The type.</param>
/// <param name="YearId">The year.</param>
/// <param name="ValidFrom">The first day, today by default.</param>
/// <param name="ValidTo">The last day.</param>
/// <param name="Notes">The notes.</param>
public sealed record RegistryTypeAssignmentFields(
    [property: JsonPropertyName("registry_type_id")] string? RegistryTypeId,
    [property: JsonPropertyName("year_id")] string? YearId,
    [property: JsonPropertyName("valid_from")] string? ValidFrom,
    [property: JsonPropertyName("valid_to")] string? ValidTo,
    [property: JsonPropertyName("notes")] string? Notes);

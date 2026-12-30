// <copyright file="MemberRegistryAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>A registry type a person holds over a period.</summary>
/// <param name="Id">The assignment.</param>
/// <param name="RegistryTypeId">The type.</param>
/// <param name="Code">The type code.</param>
/// <param name="Name">The type name.</param>
/// <param name="YearId">The year.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
public sealed record MemberRegistryAssignmentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("registry_type_id")] Guid RegistryTypeId,
    [property: JsonPropertyName("code")] string? Code,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("year_id")] Guid? YearId,
    [property: JsonPropertyName("valid_from")] DateOnly ValidFrom,
    [property: JsonPropertyName("valid_to")] DateOnly? ValidTo);

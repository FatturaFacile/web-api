// <copyright file="CustomFieldFormDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>What a form renders.</summary>
/// <param name="EntityType">The entity.</param>
/// <param name="StandardFields">The columns of the entity rules can read.</param>
/// <param name="Fields">The active fields.</param>
/// <param name="Layout">The layout.</param>
public sealed record CustomFieldFormDto(
    string EntityType,
    IReadOnlyList<string> StandardFields,
    IReadOnlyList<CustomFieldDefinitionDto> Fields,
    CustomFieldLayoutDto Layout);

// <copyright file="CustomFieldCatalogsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>The closed lists of the module.</summary>
/// <param name="Entities">The entities.</param>
/// <param name="FieldTypes">The data types.</param>
/// <param name="ReferenceTargets">The reference targets.</param>
/// <param name="ConditionOperators">The rule operators.</param>
/// <param name="FilterOperators">The grid filter operators.</param>
/// <param name="FormulaFunctions">The formula functions.</param>
/// <param name="DocumentTypes">The printable documents.</param>
/// <param name="Blocks">The template blocks.</param>
/// <param name="Variables">The template variables by group.</param>
/// <param name="PageFormats">The page formats.</param>
/// <param name="Languages">The template languages.</param>
public sealed record CustomFieldCatalogsDto(
    IReadOnlyList<CustomFieldEntityDto> Entities,
    IReadOnlyList<string> FieldTypes,
    IReadOnlyList<string> ReferenceTargets,
    IReadOnlyList<string> ConditionOperators,
    IReadOnlyList<string> FilterOperators,
    IReadOnlyList<string> FormulaFunctions,
    IReadOnlyList<string> DocumentTypes,
    IReadOnlyDictionary<string, CustomFieldBlockDto> Blocks,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Variables,
    IReadOnlyList<string> PageFormats,
    IReadOnlyList<string> Languages);

// <copyright file="CustomFieldRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>The custom field values of a record.</summary>
/// <param name="CustomFields">The stored values by key, formulas included.</param>
/// <param name="CustomFieldsDisplay">The labels of options and referenced records, and the formula results, by key.</param>
public sealed record CustomFieldRecordDto(
    IReadOnlyDictionary<string, object?> CustomFields,
    IReadOnlyDictionary<string, object?> CustomFieldsDisplay);

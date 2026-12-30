// <copyright file="CustomFieldEntityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>An entity with custom fields.</summary>
/// <param name="Value">The entity.</param>
/// <param name="StandardFields">The columns rules can read.</param>
public sealed record CustomFieldEntityDto(string Value, IReadOnlyList<string> StandardFields);

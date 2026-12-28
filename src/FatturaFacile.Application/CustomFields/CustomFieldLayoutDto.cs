// <copyright file="CustomFieldLayoutDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>The layout of a form.</summary>
/// <param name="Tabs">The tabs.</param>
public sealed record CustomFieldLayoutDto(IReadOnlyList<CustomFieldLayoutTabDto> Tabs);

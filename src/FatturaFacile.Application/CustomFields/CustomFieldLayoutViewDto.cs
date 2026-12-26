// <copyright file="CustomFieldLayoutViewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>The layout of an entity.</summary>
/// <param name="EntityType">The entity.</param>
/// <param name="Layout">The layout.</param>
public sealed record CustomFieldLayoutViewDto(string EntityType, CustomFieldLayoutDto Layout);

// <copyright file="CustomFieldReferenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A record an entity reference field can point to.</summary>
/// <param name="Id">The record.</param>
/// <param name="Label">The display label.</param>
public sealed record CustomFieldReferenceDto(Guid Id, string Label);

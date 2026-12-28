// <copyright file="SearchCustomFieldReferencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Searches the records a reference field can point to.</summary>
/// <param name="Target">The target.</param>
/// <param name="Term">The text to find.</param>
/// <param name="Limit">The most results.</param>
public sealed record SearchCustomFieldReferencesQuery(string Target, string? Term, int? Limit) : IRequest<IReadOnlyList<CustomFieldReferenceDto>>;

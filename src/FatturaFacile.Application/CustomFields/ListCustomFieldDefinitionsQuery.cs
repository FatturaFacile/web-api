// <copyright file="ListCustomFieldDefinitionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Lists the definitions.</summary>
/// <param name="EntityType">The entity; an unknown one does not filter.</param>
/// <param name="WithArchived">Whether the archived ones are included.</param>
public sealed record ListCustomFieldDefinitionsQuery(string? EntityType, bool WithArchived) : IRequest<IReadOnlyList<CustomFieldDefinitionDto>>;

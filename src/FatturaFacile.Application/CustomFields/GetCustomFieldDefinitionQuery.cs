// <copyright file="GetCustomFieldDefinitionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reads a definition, archived or not.</summary>
/// <param name="Id">The definition.</param>
public sealed record GetCustomFieldDefinitionQuery(Guid Id) : IRequest<CustomFieldDefinitionDto>;

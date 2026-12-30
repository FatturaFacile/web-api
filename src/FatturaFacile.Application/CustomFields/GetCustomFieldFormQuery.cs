// <copyright file="GetCustomFieldFormQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reads what the form of an entity renders.</summary>
/// <param name="Entity">The entity.</param>
public sealed record GetCustomFieldFormQuery(string Entity) : IRequest<CustomFieldFormDto>;

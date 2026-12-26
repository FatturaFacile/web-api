// <copyright file="GetCustomFieldLayoutQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reads the form layout of an entity.</summary>
/// <param name="Entity">The entity.</param>
public sealed record GetCustomFieldLayoutQuery(string Entity) : IRequest<CustomFieldLayoutViewDto>;

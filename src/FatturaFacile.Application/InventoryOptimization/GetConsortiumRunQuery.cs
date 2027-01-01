// <copyright file="GetConsortiumRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get consortium run query.</summary>
/// <param name="Id">The id.</param>
public sealed record GetConsortiumRunQuery(Guid Id) : IRequest<ConsortiumRunDto>;

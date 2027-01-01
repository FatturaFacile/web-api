// <copyright file="GetConsortiumQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get consortium query.</summary>
/// <param name="Id">The id.</param>
public sealed record GetConsortiumQuery(Guid Id) : IRequest<ConsortiumDto>;

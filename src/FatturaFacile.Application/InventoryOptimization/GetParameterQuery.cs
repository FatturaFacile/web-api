// <copyright file="GetParameterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get parameter query.</summary>
/// <param name="Id">The id.</param>
public sealed record GetParameterQuery(Guid Id) : IRequest<ParameterDetailDto>;

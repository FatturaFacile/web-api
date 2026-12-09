// <copyright file="GetPpeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Gets an item of the register.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record GetPpeQuery(Guid Id) : IRequest<PpeDto>;

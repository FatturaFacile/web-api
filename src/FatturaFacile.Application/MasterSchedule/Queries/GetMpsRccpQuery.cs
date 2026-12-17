// <copyright file="GetMpsRccpQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Reads the capacity load of a horizon.</summary>
/// <param name="HorizonId">The horizon.</param>
public sealed record GetMpsRccpQuery(Guid HorizonId) : IRequest<MpsRccpDto>;

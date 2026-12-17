// <copyright file="GetCapaActionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Reads an action.</summary>
/// <param name="Id">The action.</param>
public sealed record GetCapaActionQuery(Guid Id) : IRequest<CapaActionDto>;

// <copyright file="GetProcedureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Gets a procedure.</summary>
/// <param name="Id">The procedure.</param>
public sealed record GetProcedureQuery(Guid Id) : IRequest<ProcedureDto>;

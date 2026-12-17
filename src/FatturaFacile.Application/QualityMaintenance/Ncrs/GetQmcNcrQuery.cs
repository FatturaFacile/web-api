// <copyright file="GetQmcNcrQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Reads a non-conformity with details, CAPA actions and 8D reports.</summary>
/// <param name="Id">The non-conformity.</param>
public sealed record GetQmcNcrQuery(Guid Id) : IRequest<QmcNcrDto>;

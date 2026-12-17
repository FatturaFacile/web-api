// <copyright file="GetQualityEightDQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Gets an 8D investigation with its NCRs and tasks.</summary>
/// <param name="Id">The investigation.</param>
public sealed record GetQualityEightDQuery(Guid Id) : IRequest<QualityEightDDto>;

// <copyright file="ListMpsHorizonsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Horizons;

/// <summary>Lists the planning horizons.</summary>
/// <param name="ActiveOnly">Whether to list the active ones only.</param>
public sealed record ListMpsHorizonsQuery(bool ActiveOnly) : IRequest<IReadOnlyList<MpsHorizonDto>>;

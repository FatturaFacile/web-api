// <copyright file="GetConsignmentValuationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The valuation split.
/// </summary>
public sealed record GetConsignmentValuationQuery : IRequest<ConsignmentValuationDto>;

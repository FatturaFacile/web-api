// <copyright file="CalculateMarginQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>Calculates margin and markup; nothing is stored.</summary>
/// <param name="Input">The input.</param>
public sealed record CalculateMarginQuery(MarginInput Input) : IRequest<MarginResultDto>;

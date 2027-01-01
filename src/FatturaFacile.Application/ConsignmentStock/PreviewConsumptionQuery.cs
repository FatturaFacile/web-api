// <copyright file="PreviewConsumptionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Allocates a consumption without posting it.
/// </summary>
/// <param name="Declaration">The declaration.</param>
public sealed record PreviewConsumptionQuery(
    DeclareConsumptionCommand Declaration)
    : IRequest<ConsignmentConsumptionResultDto>;

// <copyright file="ListArubaSimulatorTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the notifications the simulator can produce.</summary>
public sealed record ListArubaSimulatorTypesQuery : IRequest<ArubaSimulatorTypesDto>;

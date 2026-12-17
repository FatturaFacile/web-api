// <copyright file="GetCmmsPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Reads a maintenance plan.</summary>
/// <param name="Id">The plan.</param>
public sealed record GetCmmsPlanQuery(Guid Id) : IRequest<CmmsPlanDto>;

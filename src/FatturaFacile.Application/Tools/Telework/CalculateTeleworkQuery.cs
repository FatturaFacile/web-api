// <copyright file="CalculateTeleworkQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>Calculates the telework share; nothing is stored.</summary>
/// <param name="Input">The input.</param>
public sealed record CalculateTeleworkQuery(TeleworkInput Input) : IRequest<TeleworkDto>;

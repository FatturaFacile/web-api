// <copyright file="GetLex398MonitorQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Reads the commercial income of a year against the ceiling.</summary>
/// <param name="Year">The year.</param>
public sealed record GetLex398MonitorQuery(int Year) : IRequest<Lex398MonitorDto>;

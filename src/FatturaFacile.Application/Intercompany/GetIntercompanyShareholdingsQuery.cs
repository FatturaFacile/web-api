// <copyright file="GetIntercompanyShareholdingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the shareholdings of a run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record GetIntercompanyShareholdingsQuery(Guid RunId) : IRequest<IntercompanyShareholdingsDto>;

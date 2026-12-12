// <copyright file="GetCastellettoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The castelletto of every bank account.</summary>
public sealed record GetCastellettoQuery : IQuery<IReadOnlyList<CastellettoDto>>;

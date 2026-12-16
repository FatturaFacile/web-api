// <copyright file="GetHoldingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Shows a securities position.</summary>
/// <param name="Id">The position.</param>
public sealed record GetHoldingQuery(Guid Id) : IQuery<HoldingDto>;

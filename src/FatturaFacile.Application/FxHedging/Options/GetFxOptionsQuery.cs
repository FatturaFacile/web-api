// <copyright file="GetFxOptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Options;

/// <summary>Gets the enumerations and defaults of the FX hedging screens.</summary>
public sealed record GetFxOptionsQuery : IQuery<FxOptionsDto>;

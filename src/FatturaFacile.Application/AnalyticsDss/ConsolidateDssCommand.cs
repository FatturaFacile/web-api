// <copyright file="ConsolidateDssCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Consolidates the analytical figures; they are computed live, so nothing is written.</summary>
public sealed record ConsolidateDssCommand : ICommand<DssConsolidationDto>;

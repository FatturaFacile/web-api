// <copyright file="GetProfitabilityWaterfallQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Reads the profitability waterfall of a project: the revenue, then each cost source, down to the gross margin.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetProfitabilityWaterfallQuery(Guid ProjectId) : IQuery<IReadOnlyDictionary<string, object?>>;

// <copyright file="GetBiOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The landing page figures of the module.</summary>
public sealed record GetBiOverviewQuery : IQuery<BiOverviewDto>;

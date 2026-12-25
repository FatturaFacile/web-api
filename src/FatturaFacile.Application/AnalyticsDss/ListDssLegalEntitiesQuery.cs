// <copyright file="ListDssLegalEntitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Lists the legal entities the user can select.</summary>
public sealed record ListDssLegalEntitiesQuery : IQuery<IReadOnlyList<DssLegalEntityDto>>;

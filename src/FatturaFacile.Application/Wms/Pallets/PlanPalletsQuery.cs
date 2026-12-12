// <copyright file="PlanPalletsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Plans the pallets without building them.
/// </summary>
/// <param name="Criteria">The criteria.</param>
public sealed record PlanPalletsQuery(PalletCriteria Criteria) : IQuery<PalletPlanDto>;

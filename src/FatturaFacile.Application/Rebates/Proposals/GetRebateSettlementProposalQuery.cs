// <copyright file="GetRebateSettlementProposalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Gets a settlement proposal with its agreement, its breakdown and its accruals ("GET /api/v1/rebates/settlement-proposals/{id}").
/// </summary>
/// <param name="SettlementId">The proposal.</param>
public sealed record GetRebateSettlementProposalQuery(Guid SettlementId) : IQuery<RebateSettlementDto>;

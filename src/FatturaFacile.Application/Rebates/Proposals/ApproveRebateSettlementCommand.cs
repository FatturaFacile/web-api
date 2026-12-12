// <copyright file="ApproveRebateSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Approves a settlement proposal that is pending approval ("POST /api/v1/rebates/settlement-proposals/{id}/approve").
/// </summary>
/// <param name="SettlementId">The proposal.</param>
public sealed record ApproveRebateSettlementCommand(Guid SettlementId) : ICommand<RebateSettlementDto>, ITransactionalRequest, IRebateSettlementStep
{
    /// <inheritdoc/>
    public Optional<int?> Version { get; init; }
}

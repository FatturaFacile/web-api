// <copyright file="CancelRebateSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Cancels a settlement proposal that is not settled; its accruals are open again ("POST /api/v1/rebates/settlement-proposals/{id}/cancel").
/// </summary>
/// <param name="SettlementId">The proposal.</param>
public sealed record CancelRebateSettlementCommand(Guid SettlementId) : ICommand<RebateSettlementDto>, ITransactionalRequest, IRebateSettlementStep
{
    /// <inheritdoc/>
    public Optional<int?> Version { get; init; }
}

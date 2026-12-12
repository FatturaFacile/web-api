// <copyright file="SubmitRebateSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Submits a draft settlement proposal for approval ("POST /api/v1/rebates/settlement-proposals/{id}/submit").
/// </summary>
/// <param name="SettlementId">The proposal.</param>
public sealed record SubmitRebateSettlementCommand(Guid SettlementId) : ICommand<RebateSettlementDto>, ITransactionalRequest, IRebateSettlementStep
{
    /// <inheritdoc/>
    public Optional<int?> Version { get; init; }
}

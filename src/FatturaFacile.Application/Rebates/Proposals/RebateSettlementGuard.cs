// <copyright file="RebateSettlementGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Checks that a step of the workflow of a settlement proposal is allowed (Laravel "SettlementProposalService::assertTransition").
/// </summary>
public static class RebateSettlementGuard
{
    /// <summary>Checks the status of the proposal and, when the caller sent one, its version.</summary>
    /// <param name="settlement">The proposal.</param>
    /// <param name="allowed">The statuses the step may start from.</param>
    /// <param name="version">The version the caller read, when sent.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The status does not allow the step, or the version is outdated.</exception>
    public static void Assert(RebateSettlement settlement, IReadOnlyList<string> allowed, Optional<int?> version)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!allowed.Contains(settlement.Status, StringComparer.Ordinal))
        {
            throw RebateErrors.SettlementInvalidTransition(settlement.Status);
        }

        if (version.Value is { } sent && sent != settlement.Version)
        {
            throw RebateErrors.SettlementVersionConflict();
        }
    }
}

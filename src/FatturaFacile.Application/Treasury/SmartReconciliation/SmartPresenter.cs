// <copyright file="SmartPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Maps lines and proposals to their responses.</summary>
public static class SmartPresenter
{
    /// <summary>Maps a proposal.</summary>
    /// <param name="proposal">The proposal.</param>
    /// <returns>The response.</returns>
    public static SmartProposalDto Present(ReconciliationProposal proposal)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        return new SmartProposalDto(
            proposal.Id,
            proposal.BankStatementLineId,
            proposal.DocumentType,
            proposal.DocumentId,
            proposal.DocumentNumber,
            proposal.Rule,
            proposal.Confidence,
            proposal.Kind,
            proposal.Reasons.Split(',', StringSplitOptions.RemoveEmptyEntries),
            proposal.MatchedAmount,
            proposal.FeeAmount,
            proposal.FxDifference,
            proposal.ResidualAmount,
            proposal.Currency,
            proposal.Status,
            proposal.AppliedAt);
    }

    /// <summary>Maps a line with its proposals.</summary>
    /// <param name="line">The line.</param>
    /// <param name="proposals">The proposals.</param>
    /// <returns>The response.</returns>
    public static SmartLineDto Present(BankStatementLine line, IEnumerable<ReconciliationProposal> proposals)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(proposals);
        return new SmartLineDto(
            line.Id,
            line.BankStatementId,
            line.LineNumber,
            line.BookingDate,
            line.ValueDate,
            line.Direction,
            line.Amount,
            line.FeeAmount,
            line.Currency,
            line.Reference,
            line.QrReference,
            line.Description,
            line.CounterpartName,
            line.CounterpartIban,
            line.Reconciled,
            line.ReconciliationType,
            line.MatchedDocumentId,
            proposals.OrderByDescending(p => p.Confidence).ThenBy(p => MatchRules.Rank(p.Rule)).Select(Present).ToList());
    }
}

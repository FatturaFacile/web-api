// <copyright file="SmartProposalStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Computes and keeps the proposals of a line; a rejected one is never proposed again.</summary>
/// <param name="data">The repositories.</param>
/// <param name="engine">The matching engine.</param>
public sealed class SmartProposalStore(SmartRepositories data, SmartReconciliationEngine engine)
{
    /// <summary>Recomputes the pending proposals of a line (not saved).</summary>
    /// <param name="line">The line.</param>
    /// <param name="settings">The tuning.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pending proposals, best first.</returns>
    public Task<IReadOnlyList<ReconciliationProposal>> RefreshAsync(BankStatementLine line, SmartSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(settings);
        return RefreshCoreAsync(line, settings, cancellationToken);
    }

    private static void Fill(ReconciliationProposal proposal, ProposalCandidate candidate)
    {
        var assessment = candidate.Assessment;
        proposal.DocumentNumber = candidate.Document.Number;
        proposal.Currency = candidate.Document.Currency;
        proposal.Rule = candidate.Rule;
        proposal.Confidence = candidate.Confidence;
        proposal.Kind = assessment.Kind;
        proposal.Reasons = string.Join(',', candidate.Reasons);
        proposal.MatchedAmount = assessment.MatchedAmount;
        proposal.FeeAmount = assessment.FeeAmount;
        proposal.FxDifference = assessment.FxDifference;
        proposal.ResidualAmount = assessment.ResidualAmount;
        proposal.Rate = assessment.Rate;
        proposal.Status = ReconciliationProposalStatuses.Pending;
        proposal.AppliedAt = null;
        proposal.AppliedBy = null;
        proposal.FxPostingId = null;
    }

    private async Task<IReadOnlyList<ReconciliationProposal>> RefreshCoreAsync(BankStatementLine line, SmartSettings settings, CancellationToken cancellationToken)
    {
        var stored = (await data.Proposals.ListAsync(p => p.BankStatementLineId == line.Id, cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var old in stored.Where(p => string.Equals(p.Status, ReconciliationProposalStatuses.Pending, StringComparison.Ordinal)))
        {
            old.Status = ReconciliationProposalStatuses.Superseded;
            data.Proposals.Update(old);
        }

        var pending = new List<ReconciliationProposal>();
        var candidates = line.Reconciled
            ? []
            : await engine.ProposeAsync(line, settings, cancellationToken).ConfigureAwait(false);
        foreach (var candidate in candidates)
        {
            var proposal = stored.Find(p => p.DocumentId == candidate.Document.Id && string.Equals(p.DocumentType, candidate.Document.Type, StringComparison.Ordinal));
            if (string.Equals(proposal?.Status, ReconciliationProposalStatuses.Rejected, StringComparison.Ordinal))
            {
                continue;
            }

            var isNew = proposal is null;
            proposal ??= new ReconciliationProposal { BankStatementLineId = line.Id, DocumentType = candidate.Document.Type, DocumentId = candidate.Document.Id };
            Fill(proposal, candidate);
            if (isNew)
            {
                await data.Proposals.AddAsync(proposal, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                data.Proposals.Update(proposal);
            }

            pending.Add(proposal);
        }

        return pending;
    }
}

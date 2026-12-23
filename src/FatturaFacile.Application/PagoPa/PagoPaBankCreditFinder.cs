// <copyright file="PagoPaBankCreditFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Finds the bank credit of a flow of the settlement: the one the user chose or the flow already has, else the incoming movement
/// that carries the IUR of the flow.
/// </summary>
/// <param name="flows">The flows.</param>
/// <param name="bankLines">The lines of the bank statements.</param>
public sealed class PagoPaBankCreditFinder(IRepository<PagoPaFdrFlow> flows, IRepository<BankStatementLine> bankLines)
{
    /// <summary>Finds the credit of a flow.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="bankLineId">The credit the user chose, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked credit, or <see langword="null"/> when none carries the flow.</returns>
    public Task<BankStatementLine?> ResolveAsync(PagoPaFdrFlow flow, Guid? bankLineId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(flow);
        return ResolveCoreAsync(flow, bankLineId, cancellationToken);
    }

    private static bool Carries(BankStatementLine line, string iur) =>
        new[] { line.Reference, line.Description, line.EntryReference, line.QrReference }
            .Any(text => (text ?? string.Empty).Contains(iur, StringComparison.OrdinalIgnoreCase));

    private async Task<BankStatementLine?> ResolveCoreAsync(PagoPaFdrFlow flow, Guid? bankLineId, CancellationToken cancellationToken)
    {
        var wanted = bankLineId ?? flow.MatchedBankTransactionId;
        if (wanted is { } id)
        {
            var line = await bankLines.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            var taken = await flows.AnyAsync(f => f.MatchedBankTransactionId == id && f.Id != flow.Id, cancellationToken).ConfigureAwait(false);
            var free = line is not null && (!line.Reconciled || line.MatchedDocumentId == flow.Id);
            var usable = line is { IsDeleted: false } && string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal);
            return usable && !taken && free
                ? line
                : throw PagoPaErrors.InvalidBankLine();
        }

        return await FindCreditAsync(flow, cancellationToken).ConfigureAwait(false);
    }

    private async Task<BankStatementLine?> FindCreditAsync(PagoPaFdrFlow flow, CancellationToken cancellationToken)
    {
        var iur = flow.Iur;
        if (string.IsNullOrWhiteSpace(iur))
        {
            return null;
        }

        var flowId = flow.Id;
        var used = (await flows.ListAsync(f => f.MatchedBankTransactionId != null && f.Id != flowId, cancellationToken).ConfigureAwait(false))
            .Select(f => f.MatchedBankTransactionId)
            .ToHashSet();
        var credits = await bankLines.ListAsync(
            l => l.Direction == BankingVocabulary.Credit && (l.MatchedDocumentId == null || l.MatchedDocumentId == flowId),
            cancellationToken).ConfigureAwait(false);
        var chosen = credits
            .Where(l => !used.Contains(l.Id) && Carries(l, iur))
            .OrderBy(l => l.Reconciled)
            .ThenBy(l => l.Id)
            .FirstOrDefault();
        return chosen is null ? null : await bankLines.GetByIdAsync(chosen.Id, cancellationToken).ConfigureAwait(false);
    }
}

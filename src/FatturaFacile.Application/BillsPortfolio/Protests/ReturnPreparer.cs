// <copyright file="ReturnPreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Checks a return and computes its figures and entry (Laravel "ProtestService::prepare").</summary>
/// <param name="trail">The audit trail.</param>
/// <param name="listItems">The list items.</param>
/// <param name="clock">The clock.</param>
public sealed class ReturnPreparer(EffectTrail trail, ListItems listItems, IDateTimeProvider clock)
{
    /// <summary>Prepares the return of an effect.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="request">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures and the entry.</returns>
    public Task<PreparedReturn> PrepareAsync(PortfolioEffect effect, RegisterReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        ArgumentNullException.ThrowIfNull(request);
        return PrepareCoreAsync(effect, request, cancellationToken);
    }

    private async Task<PreparedReturn> PrepareCoreAsync(PortfolioEffect effect, RegisterReturnCommand request, CancellationToken cancellationToken)
    {
        var kind = request.Kind.Value!;
        var target = DossierKinds.StatusOf(kind);
        if (!EffectStatuses.CanMove(effect.Status, target, effect.EffectType))
        {
            throw BillsPortfolioErrors.IllegalTransition(effect.Status, target);
        }

        var bankFees = StampDutyCalculator.Round(request.BankFeesAmount.Value ?? 0m);
        var protestFees = StampDutyCalculator.Round(request.ProtestFeesAmount.Value ?? 0m);
        var interest = StampDutyCalculator.Round(request.DefaultInterestAmount.Value ?? 0m);
        if (string.Equals(kind, DossierKinds.Recall, StringComparison.Ordinal) && (protestFees > 0m || interest > 0m))
        {
            throw BillsPortfolioErrors.RecallHasNoProtestCosts();
        }

        if (!string.Equals(kind, DossierKinds.Protest, StringComparison.Ordinal) && protestFees > 0m)
        {
            throw BillsPortfolioErrors.ProtestFeesRequireProtest();
        }

        var receivable = string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal);
        var item = EffectStatuses.IsWithBank(effect.Status)
            ? await listItems.OpenOfAsync(effect.Id, cancellationToken).ConfigureAwait(false)
            : null;
        var bank = item is null
            ? request.BankAccountId.Value
            : await listItems.BankAccountOfAsync(item, cancellationToken).ConfigureAwait(false);
        var outlays = bankFees + protestFees;
        var needsBank = outlays > 0m || (interest > 0m && !receivable);
        if (needsBank && bank is null && !string.Equals(effect.Status, EffectStatuses.Endorsed, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.BankAccountRequired();
        }

        var contingent = await trail.ContingentRecordedAsync(effect.Id, cancellationToken).ConfigureAwait(false);
        var (source, prefix) = kind switch
        {
            DossierKinds.Recall => (JournalTypes.PortfolioRecallSource, "EFF-RIC"),
            DossierKinds.Unpaid => (JournalTypes.PortfolioUnpaidSource, "EFF-INS"),
            _ => (JournalTypes.PortfolioProtestSource, "EFF-PRT"),
        };
        var entry = new PortfolioEntry(
            effect,
            source,
            prefix,
            request.EventDate.Value ?? DateOnly.FromDateTime(clock.UtcNow),
            "Effetto " + effect.ProtocolNumber + ": " + kind,
            bank,
            PortfolioPostingPlanner.Returned(effect, bankFees, protestFees, interest, contingent, item?.ExposureAmount ?? 0m));
        return new PreparedReturn(kind, target, bankFees, protestFees, interest, receivable ? outlays + interest : 0m, entry) { Item = item };
    }
}

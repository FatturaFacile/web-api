// <copyright file="PreviewReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Handles <see cref="PreviewReturnQuery"/> (Laravel "ProtestService::preview").</summary>
/// <param name="effects">The effects.</param>
/// <param name="preparer">The checks and figures.</param>
/// <param name="ledger">The ledger entries.</param>
/// <param name="receivables">The covered installments.</param>
public sealed class PreviewReturnQueryHandler(IRepository<PortfolioEffect> effects, ReturnPreparer preparer, PortfolioLedger ledger, ReopenedReceivables receivables)
    : IRequestHandler<PreviewReturnQuery, ReturnPreviewDto>
{
    /// <inheritdoc/>
    public Task<ReturnPreviewDto> Handle(PreviewReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReturnPreviewDto> HandleCoreAsync(PreviewReturnQuery request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.Return.EffectId, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        var prepared = await preparer.PrepareAsync(effect, request.Return, cancellationToken).ConfigureAwait(false);
        var covered = (await receivables.AllocationsAsync(effect.Id, cancellationToken).ConfigureAwait(false)).Where(a => a.ReversedAt is null).ToList();
        var receivable = string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal);
        var nominalReopens = string.Equals(effect.Status, EffectStatuses.Unpaid, StringComparison.Ordinal) ? 0m : effect.Amount;
        return new ReturnPreviewDto(
            prepared.Kind,
            effect.Status,
            prepared.ToStatus,
            effect.Amount,
            prepared.BankFees,
            prepared.ProtestFees,
            prepared.Interest,
            prepared.Recharged,
            receivable ? nominalReopens + prepared.Recharged : 0m,
            FeesVatExempt: true,
            await ledger.DescribeAsync(prepared.Entry, cancellationToken).ConfigureAwait(false),
            [.. covered.Select(a => new ReopenedInstallmentPreviewDto(a.InvoiceInstallmentId, a.InvoiceId, a.Amount))],
            CastellettoReleasedAmount: prepared.Item?.ExposureAmount ?? 0m,
            string.Equals(effect.Status, EffectStatuses.Endorsed, StringComparison.Ordinal),
            DossierKinds.BlocksCredit(prepared.Kind) && receivable && effect.CustomerId is not null);
    }
}

// <copyright file="EndorseEffectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Handles <see cref="EndorseEffectCommand"/> (Laravel "EffectLifecycle::endorse").</summary>
/// <param name="effects">The effects.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="coverage">The schedule coverage.</param>
/// <param name="ledger">The ledger entries.</param>
/// <param name="trail">The audit trail.</param>
/// <param name="reader">The effect reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EndorseEffectCommandHandler(
    IRepository<PortfolioEffect> effects,
    IRepository<Contact> contacts,
    EffectCoverage coverage,
    PortfolioLedger ledger,
    EffectTrail trail,
    EffectReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EndorseEffectCommand, EffectDto>
{
    /// <inheritdoc/>
    public Task<EffectDto> Handle(EndorseEffectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EffectDto> HandleCoreAsync(EndorseEffectCommand request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        if (!string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.OnlyReceivableEffects();
        }

        var from = effect.Status;
        if (!EffectStatuses.CanMove(from, EffectStatuses.Endorsed, effect.EffectType))
        {
            throw BillsPortfolioErrors.IllegalTransition(from, EffectStatuses.Endorsed);
        }

        var supplierId = request.SupplierId.Value!.Value;
        var supplier = await contacts.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false);
        if (supplier is null || !ContactTypes.SupplierSide.Contains(supplier.Type, StringComparer.Ordinal))
        {
            throw BillsPortfolioErrors.SupplierRequired();
        }

        var rows = (request.Allocations.Value ?? []).Select(r => (r.ApOpenItemId!.Value, StampDutyCalculator.Round(r.Amount!.Value))).ToList();
        var offset = rows.Sum(r => r.Item2);
        if (rows.Count > 0 && offset != effect.Amount)
        {
            throw BillsPortfolioErrors.EndorsementAmountMismatch(effect.Amount, offset);
        }

        var date = request.EndorsedAt.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        effect.Endorse(supplierId, date);
        var lines = PortfolioPostingPlanner.Endorsement(effect);
        var entry = await ledger.PostAsync(
            new PortfolioEntry(effect, JournalTypes.PortfolioEndorsementSource, "EFF-GIR", date, "Effetto " + effect.ProtocolNumber + ": girata a fornitore", BankAccountId: null, lines),
            cancellationToken).ConfigureAwait(false);
        await coverage.SettlePayablesAsync(effect, new PayableSettlement(supplierId, PortfolioAllocationKinds.EndorsementOffset, rows, date), cancellationToken).ConfigureAwait(false);
        effects.Update(effect);
        await trail.RecordAsync(
            new EffectStep(effect.Id, EffectLifecycleEvent.Endorsed, effect.Status, date)
            {
                FromStatus = from,
                Amount = effect.Amount,
                JournalEntryId = entry,
                Notes = request.Notes.Value,
                Financials = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["contingent_memo"] = true,
                    ["supplier_id"] = supplierId,
                    ["open_items_offset"] = offset,
                },
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(effect.Id, cancellationToken).ConfigureAwait(false);
    }
}
